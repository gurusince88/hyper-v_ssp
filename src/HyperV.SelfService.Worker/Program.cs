using HyperV.SelfService.Shared.Data;
using HyperV.SelfService.Worker.Jobs;
using HyperV.SelfService.Worker.Services;
using Hangfire;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// DB (SQLite for development)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Hangfire (InMemory for development)
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseInMemoryStorage());

builder.Services.AddHangfireServer();

// Services
builder.Services.AddSingleton<PowerShellService>();
builder.Services.AddTransient<VmJobs>();

var host = builder.Build();

// Ensure DB Created (Simplistic migration for MVP)
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

host.Run();
