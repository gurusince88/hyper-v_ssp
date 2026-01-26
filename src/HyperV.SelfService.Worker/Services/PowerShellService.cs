using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Text.Json;
using HyperV.SelfService.Shared.Models;

namespace HyperV.SelfService.Worker.Services;

public class PowerShellService
{
    private readonly ILogger<PowerShellService> _logger;
    private readonly string _modulePath;

    public PowerShellService(ILogger<PowerShellService> logger, IConfiguration config)
    {
        _logger = logger;
        _modulePath = Path.GetFullPath(config["PowerShell:ModulePath"] ?? "..\\HyperV.SelfService.Automation\\HyperV.SelfService.Automation.psd1");
    }

    public async Task ProvisionVmAsync(string vmName, CatalogItem catalogItem, string? hostName = null, string? storagePath = null)
    {
        _logger.LogInformation("Starting provisioning for {VmName} on {Host}", vmName, hostName ?? "local");

        using var ps = PowerShell.Create();
        
        // Import Module
        ps.AddCommand("Import-Module").AddParameter("Name", _modulePath).AddParameter("Force");
        ps.Invoke();
        if (ps.HadErrors) LogErrors(ps);
        ps.Commands.Clear();

        // Convert CatalogItem to Hashtable via JSON
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(catalogItem, jsonOptions);
        var hashtableScript = $"$json = '{json}'; $obj = $json | ConvertFrom-Json; @{{ hardwareProfile = $obj.hardwareProfile; storageProfile = $obj.storageProfile; networkProfile = $obj.networkProfile; id = $obj.id }}";
        
        ps.AddScript(hashtableScript);
        var catalogObj = ps.Invoke().FirstOrDefault();
        ps.Commands.Clear();

        // New-LabVM
        ps.AddCommand("New-LabVM")
          .AddParameter("Name", vmName)
          .AddParameter("CatalogItem", catalogObj);
        
        if (!string.IsNullOrEmpty(hostName))
            ps.AddParameter("ComputerName", hostName);
        
        if (!string.IsNullOrEmpty(storagePath))
            ps.AddParameter("Path", storagePath);

        var results = await ps.InvokeAsync();

        if (ps.HadErrors)
        {
            LogErrors(ps);
            throw new Exception("PowerShell execution failed.");
        }

        foreach (var result in results)
        {
            _logger.LogInformation("PS Output: {Output}", result.ToString());
        }
    }

    private void LogErrors(PowerShell ps)
    {
        foreach (var error in ps.Streams.Error)
        {
            _logger.LogError("PS Error: {Message}", error.ToString());
        }
    }

    public async Task StartVmAsync(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Starting VM via PowerShell: {VmName} on {Host}", vmName, hostName ?? "local");
        using var ps = PowerShell.Create();
        ps.AddCommand("Import-Module").AddParameter("Name", _modulePath).AddParameter("Force");
        ps.Invoke();
        ps.Commands.Clear();

        ps.AddCommand("Start-LabVM").AddParameter("Name", vmName);
        if (!string.IsNullOrEmpty(hostName))
            ps.AddParameter("ComputerName", hostName);
        
        await ps.InvokeAsync();
        if (ps.HadErrors) { LogErrors(ps); throw new Exception("Start-LabVM failed"); }
    }

    public async Task StopVmAsync(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Stopping VM via PowerShell: {VmName} on {Host}", vmName, hostName ?? "local");
        using var ps = PowerShell.Create();
        ps.AddCommand("Import-Module").AddParameter("Name", _modulePath).AddParameter("Force");
        ps.Invoke();
        ps.Commands.Clear();

        ps.AddCommand("Stop-LabVM").AddParameter("Name", vmName);
        if (!string.IsNullOrEmpty(hostName))
            ps.AddParameter("ComputerName", hostName);
        
        await ps.InvokeAsync();
        if (ps.HadErrors) { LogErrors(ps); throw new Exception("Stop-LabVM failed"); }
    }

    public async Task DeleteVmAsync(string vmName, string? hostName = null)
    {
        _logger.LogInformation("Deleting VM via PowerShell: {VmName} on {Host}", vmName, hostName ?? "local");
        using var ps = PowerShell.Create();
        ps.AddCommand("Import-Module").AddParameter("Name", _modulePath).AddParameter("Force");
        ps.Invoke();
        ps.Commands.Clear();

        ps.AddCommand("Remove-LabVM").AddParameter("Name", vmName).AddParameter("Force", true);
        if (!string.IsNullOrEmpty(hostName))
            ps.AddParameter("ComputerName", hostName);
        
        await ps.InvokeAsync();
        if (ps.HadErrors) { LogErrors(ps); throw new Exception("Remove-LabVM failed"); }
    }

    public Task<bool> TestHostAsync(string hostname)
    {
        _logger.LogInformation("Testing host connectivity: {Hostname}", hostname);
        
        return Task.Run(() =>
        {
            try
            {
                // Check if local
                var isLocal = hostname.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                              hostname.Equals(".", StringComparison.Ordinal) ||
                              hostname.Equals("127.0.0.1", StringComparison.Ordinal) ||
                              hostname.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);

                string script;
                if (isLocal)
                {
                    script = "(Get-Service -Name vmms -ErrorAction SilentlyContinue).Status -eq 'Running'";
                }
                else
                {
                    script = $@"
                        try {{
                            $result = Invoke-Command -ComputerName '{hostname}' -ScriptBlock {{
                                (Get-Service -Name vmms -ErrorAction SilentlyContinue).Status -eq 'Running'
                            }} -ErrorAction Stop
                            $result
                        }} catch {{ $false }}
                    ";
                }

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "pwsh",
                    Arguments = $"-NoProfile -NonInteractive -Command \"{script}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = System.Diagnostics.Process.Start(psi);
                var output = process!.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit(10000);

                _logger.LogInformation("PowerShell output for {Host}: {Output}", hostname, output);
                return output.Equals("True", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TestHostAsync failed for {Hostname}", hostname);
                return false;
            }
        });
    }

    public Task<DiscoveryResult?> DiscoverHostAsync(string hostname)
    {
        _logger.LogInformation("Running discovery for host: {Hostname}", hostname);
        
        return Task.Run(() =>
        {
            try
            {
                var isLocal = hostname.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                              hostname.Equals(".", StringComparison.Ordinal) ||
                              hostname.Equals("127.0.0.1", StringComparison.Ordinal) ||
                              hostname.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);

                // Build the discovery script
                var script = $@"
                    Import-Module '{_modulePath}' -Force
                    $result = Get-LabHostDiscovery -ComputerName '{hostname}'
                    $result | ConvertTo-Json -Depth 5
                ";

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "pwsh",
                    Arguments = $"-NoProfile -NonInteractive -Command \"{script.Replace("\"", "\\\"")}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = System.Diagnostics.Process.Start(psi);
                var output = process!.StandardOutput.ReadToEnd();
                var error = process.StandardError.ReadToEnd();
                process.WaitForExit(60000); // 60 second timeout

                if (!string.IsNullOrWhiteSpace(error))
                {
                    _logger.LogWarning("Discovery stderr: {Error}", error);
                }

                _logger.LogInformation("Discovery raw output length: {Length}", output.Length);

                if (string.IsNullOrWhiteSpace(output))
                {
                    return null;
                }

                // Parse JSON result
                var result = JsonSerializer.Deserialize<DiscoveryResult>(output, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DiscoverHostAsync failed for {Hostname}", hostname);
                return null;
            }
        });
    }
}

// DTO for discovery result parsing
public class DiscoveryResult
{
    public string ComputerName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Error { get; set; }
    public DiscoveredResources? Resources { get; set; }
    public List<DiscoveredSwitch>? Switches { get; set; }
    public List<DiscoveredVolume>? Volumes { get; set; }
    public List<DiscoveredVMDto>? VMs { get; set; }
}

public class DiscoveredResources
{
    public int LogicalProcessors { get; set; }
    public long TotalMemoryBytes { get; set; }
    public long AvailableMemoryBytes { get; set; }
    public string ProcessorName { get; set; } = string.Empty;
    public string OSVersion { get; set; } = string.Empty;
    public int RunningVMCount { get; set; }
    public int TotalVMCount { get; set; }
}

public class DiscoveredSwitch
{
    public string Name { get; set; } = string.Empty;
    public string SwitchType { get; set; } = string.Empty;
    public bool AllowManagementOS { get; set; }
}

public class DiscoveredVolume
{
    public string Path { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public long TotalBytes { get; set; }
    public long FreeBytes { get; set; }
    public string DriveType { get; set; } = string.Empty;
}

public class DiscoveredVMDto
{
    public string VMId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int CPUCount { get; set; }
    public long MemoryAssignedBytes { get; set; }
    public long MemoryDemandBytes { get; set; }
    public string? IPAddresses { get; set; }
    public double? Uptime { get; set; }
}
