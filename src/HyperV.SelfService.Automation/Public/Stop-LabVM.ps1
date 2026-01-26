function Stop-LabVM {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$Name,

        [Parameter(Mandatory = $false)]
        [string]$ComputerName,

        [switch]$Force
    )

    process {
        $StopScript = {
            param($Name, $Force)
            if ($Force) {
                Stop-VM -Name $Name -TurnOff -Force -ErrorAction Stop
            }
            else {
                Stop-VM -Name $Name -ErrorAction Stop
            }
            Write-Host "Stopped VM: $Name"
        }

        if ($ComputerName) {
            Invoke-Command -ComputerName $ComputerName -ScriptBlock $StopScript -ArgumentList $Name, $Force.IsPresent
        }
        else {
            & $StopScript -Name $Name -Force $Force.IsPresent
        }
    }
}
