namespace HyperV.SelfService.Shared.Models;

public class CatalogItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public HardwareProfile HardwareProfile { get; set; } = new();
    public StorageProfile StorageProfile { get; set; } = new();
    public NetworkProfile NetworkProfile { get; set; } = new();
    public ExpirationPolicy ExpirationPolicy { get; set; } = new();
}

public class HardwareProfile
{
    public int VCpuCount { get; set; }
    public long MemoryStartupBytes { get; set; }
    public bool DynamicMemoryEnabled { get; set; }
    public int Generation { get; set; } = 2;
}

public class StorageProfile
{
    public string BaseImageVhdPath { get; set; } = string.Empty;
    public int BootDiskSizeGb { get; set; }
}

public class NetworkProfile
{
    public string VSwitchName { get; set; } = string.Empty;
    public int? VlanId { get; set; }
}

public class ExpirationPolicy
{
    public int DefaultLeaseDays { get; set; }
    public int MaxLeaseDays { get; set; }
}

public class LabVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CatalogParams { get; set; } = string.Empty; // JSON
    public string Owner { get; set; } = string.Empty; // Username
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string Status { get; set; } = "Unknown"; // e.g., Provisioning, Active, Failed
    public int? HostId { get; set; } // Which Hyper-V host this VM is on
    public string? HostName { get; set; } // Cached host name for display
    public Guid? HyperVId { get; set; } // Hyper-V VM GUID for reconciliation
}

public class HyperVHost
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Display name
    public string Hostname { get; set; } = string.Empty; // FQDN or IP
    public bool IsEnabled { get; set; } = true;
    public string? Description { get; set; }
    public string VmStoragePath { get; set; } = @"C:\Hyper-V\LabVMs"; // Default path for VMs
    public string VhdLibraryPath { get; set; } = @"C:\Library\Images"; // Path to base images
    public DateTime? LastHealthCheck { get; set; }
    public DateTime? LastDiscoveryAt { get; set; }
    public string Status { get; set; } = "Unknown"; // Online, Offline, Error
    
    // Discovery data (JSON-serialized for simplicity, or separate tables)
    public HostResources? Resources { get; set; }
}

// --- Discovery Models ---

public class HostResources
{
    public int HostId { get; set; }
    public int LogicalProcessors { get; set; }
    public long TotalMemoryBytes { get; set; }
    public long AvailableMemoryBytes { get; set; }
    public string ProcessorName { get; set; } = string.Empty;
    public string OSVersion { get; set; } = string.Empty;
    public int RunningVMCount { get; set; }
    public int TotalVMCount { get; set; }
}

public class VirtualSwitch
{
    public int Id { get; set; }
    public int HostId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SwitchType { get; set; } = string.Empty; // External, Internal, Private
    public bool AllowManagementOS { get; set; }
}

public class StorageVolume
{
    public int Id { get; set; }
    public int HostId { get; set; }
    public string Path { get; set; } = string.Empty; // e.g., "C:\", "D:\"
    public string Label { get; set; } = string.Empty;
    public long TotalBytes { get; set; }
    public long FreeBytes { get; set; }
    public string DriveType { get; set; } = string.Empty; // Fixed, Removable, Network
}

public class DiscoveredVM
{
    public int Id { get; set; }
    public int HostId { get; set; }
    public Guid VMId { get; set; } // Hyper-V VM GUID
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty; // Running, Off, Paused, Saved
    public int CPUCount { get; set; }
    public long MemoryAssignedBytes { get; set; }
    public long MemoryDemandBytes { get; set; }
    public string? IPAddresses { get; set; } // JSON array
    public TimeSpan? Uptime { get; set; }
    public bool IsManagedByPortal { get; set; } // Linked to LabVm table
    public int? LabVmId { get; set; } // FK to LabVm if managed
}

