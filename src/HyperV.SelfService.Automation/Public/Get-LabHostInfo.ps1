function Get-LabHostInfo {
    <#
    .SYNOPSIS
        Gets capacity and resource information from a Hyper-V host.
    .PARAMETER ComputerName
        The hostname or IP of the Hyper-V host.
    .EXAMPLE
        Get-LabHostInfo -ComputerName "hyperv01.domain.local"
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$ComputerName
    )

    process {
        try {
            $Info = Invoke-Command -ComputerName $ComputerName -ScriptBlock {
                $OS = Get-CimInstance Win32_OperatingSystem
                $CPU = Get-CimInstance Win32_Processor | Select-Object -First 1
                $VMs = Get-VM -ErrorAction SilentlyContinue
                $Switches = Get-VMSwitch -ErrorAction SilentlyContinue

                @{
                    Hostname          = $env:COMPUTERNAME
                    TotalMemoryGB     = [math]::Round($OS.TotalVisibleMemorySize / 1MB, 2)
                    FreeMemoryGB      = [math]::Round($OS.FreePhysicalMemory / 1MB, 2)
                    ProcessorName     = $CPU.Name
                    LogicalProcessors = $CPU.NumberOfLogicalProcessors
                    VmCount           = ($VMs | Measure-Object).Count
                    RunningVmCount    = ($VMs | Where-Object State -eq 'Running' | Measure-Object).Count
                    VirtualSwitches   = ($Switches | Select-Object -ExpandProperty Name)
                }
            } -ErrorAction Stop

            [PSCustomObject]$Info
        }
        catch {
            Write-Error "Failed to get host info from $ComputerName : $_"
        }
    }
}
