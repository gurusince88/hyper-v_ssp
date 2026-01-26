function Get-LabHostDiscovery {
    <#
    .SYNOPSIS
        Discovers host resources, virtual switches, storage volumes, and VMs.
    .PARAMETER ComputerName
        The hostname or IP of the Hyper-V host. Use "localhost" for local.
    .EXAMPLE
        Get-LabHostDiscovery -ComputerName "localhost"
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$ComputerName
    )

    process {
        # Check if local
        $IsLocal = ($ComputerName -eq 'localhost') -or 
        ($ComputerName -eq '.') -or 
        ($ComputerName -eq $env:COMPUTERNAME) -or
        ($ComputerName -eq '127.0.0.1')

        $ScriptBlock = {
            # --- Resources ---
            $OS = Get-CimInstance Win32_OperatingSystem
            $CPU = Get-CimInstance Win32_Processor | Select-Object -First 1
            $VMs = Get-VM -ErrorAction SilentlyContinue

            $Resources = @{
                LogicalProcessors    = $CPU.NumberOfLogicalProcessors
                TotalMemoryBytes     = [long]($OS.TotalVisibleMemorySize * 1KB)
                AvailableMemoryBytes = [long]($OS.FreePhysicalMemory * 1KB)
                ProcessorName        = $CPU.Name
                OSVersion            = $OS.Caption
                RunningVMCount       = ($VMs | Where-Object State -eq 'Running').Count
                TotalVMCount         = $VMs.Count
            }

            # --- Virtual Switches ---
            $Switches = Get-VMSwitch -ErrorAction SilentlyContinue | ForEach-Object {
                @{
                    Name              = $_.Name
                    SwitchType        = $_.SwitchType.ToString()
                    AllowManagementOS = $_.AllowManagementOS
                }
            }

            # --- Storage Volumes ---
            $Volumes = Get-Volume -ErrorAction SilentlyContinue | 
            Where-Object { $_.DriveLetter -and $_.DriveType -eq 'Fixed' } |
            ForEach-Object {
                @{
                    Path       = "$($_.DriveLetter):\"
                    Label      = $_.FileSystemLabel
                    TotalBytes = $_.Size
                    FreeBytes  = $_.SizeRemaining
                    DriveType  = $_.DriveType.ToString()
                }
            }

            # --- VMs ---
            $DiscoveredVMs = $VMs | ForEach-Object {
                $IPs = $_.NetworkAdapters.IPAddresses | Where-Object { $_ -notmatch '^169\.254' -and $_ -match '\.' }
                @{
                    VMId                = $_.VMId.ToString()
                    Name                = $_.Name
                    State               = $_.State.ToString()
                    CPUCount            = $_.ProcessorCount
                    MemoryAssignedBytes = $_.MemoryAssigned
                    MemoryDemandBytes   = $_.MemoryDemand
                    IPAddresses         = ($IPs -join ',')
                    Uptime              = if ($_.State -eq 'Running') { $_.Uptime.TotalSeconds } else { $null }
                }
            }

            # Return discovery result
            @{
                Resources = $Resources
                Switches  = @($Switches)
                Volumes   = @($Volumes)
                VMs       = @($DiscoveredVMs)
            }
        }

        try {
            if ($IsLocal) {
                $Result = & $ScriptBlock
            }
            else {
                $Result = Invoke-Command -ComputerName $ComputerName -ScriptBlock $ScriptBlock -ErrorAction Stop
            }

            # Convert to PSCustomObject for cleaner output
            [PSCustomObject]@{
                ComputerName = $ComputerName
                Success      = $true
                Resources    = [PSCustomObject]$Result.Resources
                Switches     = $Result.Switches | ForEach-Object { [PSCustomObject]$_ }
                Volumes      = $Result.Volumes | ForEach-Object { [PSCustomObject]$_ }
                VMs          = $Result.VMs | ForEach-Object { [PSCustomObject]$_ }
                Error        = $null
            }
        }
        catch {
            [PSCustomObject]@{
                ComputerName = $ComputerName
                Success      = $false
                Resources    = $null
                Switches     = @()
                Volumes      = @()
                VMs          = @()
                Error        = $_.Exception.Message
            }
        }
    }
}
