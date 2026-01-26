function Remove-LabVM {
    <#
    .SYNOPSIS
        Removes a Lab VM and its resources.
    .PARAMETER Name
        Name of the VM.
    .PARAMETER ComputerName
        Optional. The Hyper-V host. If not specified, runs locally.
    .PARAMETER Force
        Force removal even if VM is running.
    .PARAMETER KeepDisks
        If set, does not delete the disk files.
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$Name,

        [Parameter(Mandatory = $false)]
        [string]$ComputerName,

        [switch]$Force,

        [switch]$KeepDisks
    )

    process {
        $RemoveScript = {
            param($Name, $Force, $KeepDisks)
            
            Write-Verbose "Request to remove VM: $Name"

            $VM = Get-VM -Name $Name -ErrorAction SilentlyContinue
            if (-not $VM) {
                Write-Warning "VM '$Name' not found."
                return
            }

            if ($VM.State -eq 'Running') {
                if ($Force) {
                    Write-Verbose "Stopping VM..."
                    Stop-VM -Name $Name -Force -TurnOff -ErrorAction Stop
                }
                else {
                    throw "VM is running. Use -Force to stop and remove."
                }
            }

            # Gather file paths before deletion
            $DiskPaths = $VM.HardDrives.Path

            Write-Verbose "Removing VM from Hyper-V..."
            Remove-VM -Name $Name -Force -ErrorAction Stop

            if (-not $KeepDisks) {
                Write-Verbose "Cleaning up disks..."
                foreach ($Disk in $DiskPaths) {
                    if ($Disk -and (Test-Path $Disk)) {
                        Remove-Item -Path $Disk -Force -ErrorAction SilentlyContinue
                    }
                }
                
                # Try to cleanup directory
                if ($DiskPaths -and $DiskPaths[0]) {
                    $VMPath = Split-Path -Parent $DiskPaths[0]
                    if ($VMPath -match "$Name$") {
                        Remove-Item -Path $VMPath -Recurse -Force -ErrorAction SilentlyContinue
                    }
                }
            }
            
            Write-Host "Successfully removed VM: $Name"
        }

        if ($ComputerName) {
            Invoke-Command -ComputerName $ComputerName -ScriptBlock $RemoveScript -ArgumentList $Name, $Force.IsPresent, $KeepDisks.IsPresent
        }
        else {
            & $RemoveScript -Name $Name -Force $Force.IsPresent -KeepDisks $KeepDisks.IsPresent
        }
    }
}
