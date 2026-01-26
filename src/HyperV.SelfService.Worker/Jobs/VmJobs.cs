using HyperV.SelfService.Shared.Data;
using HyperV.SelfService.Shared.Models;
using HyperV.SelfService.Worker.Services;
using Microsoft.EntityFrameworkCore;

namespace HyperV.SelfService.Worker.Jobs;

public class VmJobs
{
    private readonly PowerShellService _psService;
    private readonly ILogger<VmJobs> _logger;
    private readonly IServiceProvider _serviceProvider;

    public VmJobs(PowerShellService psService, ILogger<VmJobs> logger, IServiceProvider serviceProvider)
    {
        _psService = psService;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task Provision(string vmName, CatalogItem catalogItem, string? hostName = null, string? storagePath = null)
    {
        _logger.LogInformation("Processing Provision Job for {VmName} on host {Host}", vmName, hostName ?? "local");
        try 
        {
            await _psService.ProvisionVmAsync(vmName, catalogItem, hostName, storagePath);
            _logger.LogInformation("Provision Job Completed for {VmName}", vmName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Provision Job Failed for {VmName}", vmName);
            throw;
        }
    }

    public async Task StartVm(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Starting VM {VmName} on {Host}", vmName, hostName ?? "local");
        await _psService.StartVmAsync(vmName, hostName);
        _logger.LogInformation("VM {VmName} started", vmName);
    }

    public async Task StopVm(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Stopping VM {VmName} on {Host}", vmName, hostName ?? "local");
        await _psService.StopVmAsync(vmName, hostName);
        _logger.LogInformation("VM {VmName} stopped", vmName);
    }

    public async Task DeleteVm(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Deleting VM {VmName} on {Host}", vmName, hostName ?? "local");
        await _psService.DeleteVmAsync(vmName, hostName);
        _logger.LogInformation("VM {VmName} deleted", vmName);
    }

    public async Task TestHost(int hostId, string hostname)
    {
        _logger.LogInformation("Testing connectivity to host {Hostname}", hostname);
        
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var host = await db.Hosts.FindAsync(hostId);
        if (host == null) return;
        
        try
        {
            var result = await _psService.TestHostAsync(hostname);
            host.Status = result ? "Online" : "Offline";
            host.LastHealthCheck = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Host test failed for {Hostname}", hostname);
            host.Status = "Error";
            host.LastHealthCheck = DateTime.UtcNow;
        }
        
        await db.SaveChangesAsync();
    }

    public async Task DiscoverHost(int hostId, string hostname)
    {
        _logger.LogInformation("Running discovery for host {Hostname}", hostname);
        
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var host = await db.Hosts.FindAsync(hostId);
        if (host == null) return;
        
        try
        {
            var result = await _psService.DiscoverHostAsync(hostname);
            
            if (result == null || !result.Success)
            {
                _logger.LogWarning("Discovery failed for {Hostname}: {Error}", hostname, result?.Error ?? "Unknown error");
                return;
            }

            // Update host resources
            if (result.Resources != null)
            {
                host.Resources = new HostResources
                {
                    HostId = hostId,
                    LogicalProcessors = result.Resources.LogicalProcessors,
                    TotalMemoryBytes = result.Resources.TotalMemoryBytes,
                    AvailableMemoryBytes = result.Resources.AvailableMemoryBytes,
                    ProcessorName = result.Resources.ProcessorName,
                    OSVersion = result.Resources.OSVersion,
                    RunningVMCount = result.Resources.RunningVMCount,
                    TotalVMCount = result.Resources.TotalVMCount
                };
            }

            // Update virtual switches
            var existingSwitches = db.VirtualSwitches.Where(s => s.HostId == hostId).ToList();
            db.VirtualSwitches.RemoveRange(existingSwitches);
            
            if (result.Switches != null)
            {
                foreach (var sw in result.Switches)
                {
                    db.VirtualSwitches.Add(new VirtualSwitch
                    {
                        HostId = hostId,
                        Name = sw.Name,
                        SwitchType = sw.SwitchType,
                        AllowManagementOS = sw.AllowManagementOS
                    });
                }
            }

            // Update storage volumes
            var existingVolumes = db.StorageVolumes.Where(v => v.HostId == hostId).ToList();
            db.StorageVolumes.RemoveRange(existingVolumes);
            
            if (result.Volumes != null)
            {
                foreach (var vol in result.Volumes)
                {
                    db.StorageVolumes.Add(new StorageVolume
                    {
                        HostId = hostId,
                        Path = vol.Path,
                        Label = vol.Label,
                        TotalBytes = vol.TotalBytes,
                        FreeBytes = vol.FreeBytes,
                        DriveType = vol.DriveType
                    });
                }
            }

            // Update discovered VMs
            var existingVMs = db.DiscoveredVMs.Where(v => v.HostId == hostId).ToList();
            db.DiscoveredVMs.RemoveRange(existingVMs);
            
            if (result.VMs != null)
            {
                foreach (var vm in result.VMs)
                {
                    // Check if this VM is managed by the portal
                    var labVm = await db.LabVms.FirstOrDefaultAsync(l => l.Name == vm.Name && l.HostId == hostId);
                    
                    var discoveredVm = new DiscoveredVM
                    {
                        HostId = hostId,
                        VMId = Guid.TryParse(vm.VMId, out var vmId) ? vmId : Guid.Empty,
                        Name = vm.Name,
                        State = vm.State,
                        CPUCount = vm.CPUCount,
                        MemoryAssignedBytes = vm.MemoryAssignedBytes,
                        MemoryDemandBytes = vm.MemoryDemandBytes,
                        IPAddresses = vm.IPAddresses,
                        Uptime = vm.Uptime.HasValue ? TimeSpan.FromSeconds(vm.Uptime.Value) : null,
                        IsManagedByPortal = labVm != null,
                        LabVmId = labVm?.Id
                    };
                    db.DiscoveredVMs.Add(discoveredVm);

                    // Update LabVm status based on actual state
                    if (labVm != null)
                    {
                        labVm.Status = vm.State == "Running" ? "Running" : vm.State == "Off" ? "Stopped" : vm.State;
                        labVm.HyperVId = discoveredVm.VMId;
                    }
                }
            }

            host.LastDiscoveryAt = DateTime.UtcNow;
            host.Status = "Online";
            
            await db.SaveChangesAsync();
            _logger.LogInformation("Discovery completed for {Hostname}", hostname);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Discovery failed for {Hostname}", hostname);
        }
    }
}
