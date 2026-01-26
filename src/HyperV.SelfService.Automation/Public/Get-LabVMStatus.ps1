function Get-LabVMStatus {
    <#
    .SYNOPSIS
        Gets status of a Lab VM.
    .PARAMETER ComputerName
        Optional. The Hyper-V host. If not specified, runs locally.
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$Name,

        [Parameter(Mandatory = $false)]
        [string]$ComputerName
    )

    process {
        $StatusScript = {
            param($Name)
            $VM = Get-VM -Name $Name -ErrorAction SilentlyContinue
            if (-not $VM) {
                Write-Error "VM '$Name' not found."
                return
            }

            # IP Address (try to get from KVP)
            $IP = $VM.NetworkAdapters.IPAddresses | Where-Object { $_ -notmatch '^169\.254' -and $_ -match '\.' } | Select-Object -First 1
            
            [PSCustomObject]@{
                Name      = $VM.Name
                State     = $VM.State.ToString()
                IPAddress = $IP
                Uptime    = $VM.Uptime
                Memory    = $VM.MemoryAssigned
                Status    = $VM.Status
            }
        }

        if ($ComputerName) {
            Invoke-Command -ComputerName $ComputerName -ScriptBlock $StatusScript -ArgumentList $Name
        }
        else {
            & $StatusScript -Name $Name
        }
    }
}
