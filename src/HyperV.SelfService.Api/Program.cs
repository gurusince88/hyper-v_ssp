using Hangfire;
using HyperV.SelfService.Shared.Data;
using HyperV.SelfService.Shared.Models;
using HyperV.SelfService.Worker.Jobs;
using HyperV.SelfService.Worker.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB (SQLite for development)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Hangfire (InMemory for development) - with server so API can process jobs
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseInMemoryStorage());
builder.Services.AddHangfireServer(); // Process jobs in this process

// Register Worker Services (so VmJobs can be resolved)
builder.Services.AddSingleton<PowerShellService>();
builder.Services.AddTransient<VmJobs>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB Tables are created (for SQLite development)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboard(); // /hangfire

// --- Endpoints ---

// 1. Catalog (Mock)
var catalogItems = new List<CatalogItem>
{
    new() {
        Id = "cat-001", Name = "Windows 11 Dev", Description = "Gen2, 4GB RAM",
        HardwareProfile = { VCpuCount = 2, MemoryStartupBytes = 4294967296, DynamicMemoryEnabled = true },
        StorageProfile = { BaseImageVhdPath = "C:\\Library\\Images\\Win11.vhdx", BootDiskSizeGb = 64 },
        NetworkProfile = { VSwitchName = "Default Switch" }
    },
    new() {
        Id = "cat-002", Name = "Ubuntu 22.04", Description = "Gen2, 2GB RAM",
        HardwareProfile = { VCpuCount = 1, MemoryStartupBytes = 2147483648, DynamicMemoryEnabled = true },
        StorageProfile = { BaseImageVhdPath = "C:\\Library\\Images\\Ubuntu.vhdx", BootDiskSizeGb = 32 },
        NetworkProfile = { VSwitchName = "Default Switch" }
    }
};

app.MapGet("/api/catalog", () => catalogItems);

// 2. Deploy
app.MapPost("/api/deploy", async (string catalogId, string vmName, int? hostId, IBackgroundJobClient jobClient, AppDbContext db) => {
    var item = catalogItems.FirstOrDefault(c => c.Id == catalogId);
    if (item == null) return Results.NotFound("Catalog item not found");

    if (await db.LabVms.AnyAsync(v => v.Name == vmName))
        return Results.Conflict("VM name already taken");

    // Get host info if specified
    HyperVHost? host = null;
    if (hostId.HasValue)
    {
        host = await db.Hosts.FindAsync(hostId.Value);
        if (host == null) return Results.NotFound("Host not found");
        if (!host.IsEnabled) return Results.BadRequest("Host is disabled");
    }

    // Create DB Entry
    var vm = new LabVm
    {
        Name = vmName,
        Owner = "User", // TODO: Auth
        Status = "Provisioning",
        CreatedAt = DateTime.UtcNow,
        CatalogParams = System.Text.Json.JsonSerializer.Serialize(item),
        HostId = hostId,
        HostName = host?.Hostname
    };
    db.LabVms.Add(vm);
    await db.SaveChangesAsync();

    // Enqueue Job with host info
    jobClient.Enqueue<VmJobs>(j => j.Provision(vmName, item, host != null ? host.Hostname : null, host != null ? host.VmStoragePath : null));

    return Results.Ok(new { JobStatus = "Queued", VmId = vm.Id, Host = host?.Name ?? "local" });
});

// 3. List VMs
app.MapGet("/api/vms", async (AppDbContext db) => await db.LabVms.ToListAsync());

// 4. Control VM (Start/Stop/Delete)
app.MapPost("/api/vms/{id}/control", async (int id, string action, IBackgroundJobClient jobClient, AppDbContext db) => {
    var vm = await db.LabVms.FindAsync(id);
    if (vm == null) return Results.NotFound("VM not found");

    action = action.ToLowerInvariant();
    
    switch (action)
    {
        case "start":
            jobClient.Enqueue<VmJobs>(j => j.StartVm(vm.Name, vm.HostName));
            return Results.Ok(new { Status = "StartQueued" });
        case "stop":
            jobClient.Enqueue<VmJobs>(j => j.StopVm(vm.Name, vm.HostName));
            return Results.Ok(new { Status = "StopQueued" });
        case "delete":
            jobClient.Enqueue<VmJobs>(j => j.DeleteVm(vm.Name, vm.HostName));
            vm.Status = "Deleting";
            await db.SaveChangesAsync();
            return Results.Ok(new { Status = "DeleteQueued" });
        default:
            return Results.BadRequest("Invalid action. Use: start, stop, delete");
    }
});

// --- Host Management ---

// 5. List Hosts
app.MapGet("/api/hosts", async (AppDbContext db) => await db.Hosts.ToListAsync());

// 6. Get Host by ID
app.MapGet("/api/hosts/{id}", async (int id, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    return host is null ? Results.NotFound() : Results.Ok(host);
});

// 7. Add Host
app.MapPost("/api/hosts", async (HyperVHost host, AppDbContext db) => {
    host.Status = "Pending";
    db.Hosts.Add(host);
    await db.SaveChangesAsync();
    return Results.Created($"/api/hosts/{host.Id}", host);
});

// 8. Update Host
app.MapPut("/api/hosts/{id}", async (int id, HyperVHost updated, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    if (host is null) return Results.NotFound();
    
    host.Name = updated.Name;
    host.Hostname = updated.Hostname;
    host.IsEnabled = updated.IsEnabled;
    host.Description = updated.Description;
    host.VmStoragePath = updated.VmStoragePath;
    host.VhdLibraryPath = updated.VhdLibraryPath;
    
    await db.SaveChangesAsync();
    return Results.Ok(host);
});

// 9. Delete Host
app.MapDelete("/api/hosts/{id}", async (int id, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    if (host is null) return Results.NotFound();
    
    db.Hosts.Remove(host);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// 10. Test Host Connectivity
app.MapPost("/api/hosts/{id}/test", async (int id, IBackgroundJobClient jobClient, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    if (host is null) return Results.NotFound();
    
    jobClient.Enqueue<VmJobs>(j => j.TestHost(host.Id, host.Hostname));
    return Results.Ok(new { Status = "TestQueued" });
});

// --- Discovery Endpoints ---

// 11. Trigger Discovery
app.MapPost("/api/hosts/{id}/discover", async (int id, IBackgroundJobClient jobClient, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    if (host is null) return Results.NotFound();
    
    jobClient.Enqueue<VmJobs>(j => j.DiscoverHost(host.Id, host.Hostname));
    return Results.Ok(new { Status = "DiscoveryQueued" });
});

// 12. Get Host Resources (from last discovery)
app.MapGet("/api/hosts/{id}/resources", async (int id, AppDbContext db) => {
    var host = await db.Hosts.FindAsync(id);
    if (host is null) return Results.NotFound();
    
    return Results.Ok(new {
        host.Resources,
        host.LastDiscoveryAt
    });
});

// 13. Get Host Virtual Switches
app.MapGet("/api/hosts/{id}/switches", async (int id, AppDbContext db) => {
    return await db.VirtualSwitches.Where(s => s.HostId == id).ToListAsync();
});

// 14. Get Host Storage Volumes
app.MapGet("/api/hosts/{id}/volumes", async (int id, AppDbContext db) => {
    return await db.StorageVolumes.Where(v => v.HostId == id).ToListAsync();
});

// 15. Get Discovered VMs
app.MapGet("/api/hosts/{id}/vms", async (int id, AppDbContext db) => {
    return await db.DiscoveredVMs.Where(v => v.HostId == id).ToListAsync();
});

// 16. Get switches for deploy dropdown (all enabled hosts)
app.MapGet("/api/switches", async (int? hostId, AppDbContext db) => {
    if (hostId.HasValue)
    {
        return await db.VirtualSwitches.Where(s => s.HostId == hostId.Value).ToListAsync();
    }
    // Return switches from all enabled hosts
    var enabledHostIds = await db.Hosts.Where(h => h.IsEnabled).Select(h => h.Id).ToListAsync();
    return await db.VirtualSwitches.Where(s => enabledHostIds.Contains(s.HostId)).ToListAsync();
});

app.Run();
