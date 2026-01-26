function Start-LabVM {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$Name,

        [Parameter(Mandatory = $false)]
        [string]$ComputerName
    )

    process {
        $StartScript = {
            param($Name)
            Start-VM -Name $Name -ErrorAction Stop
            Write-Host "Started VM: $Name"
        }

        if ($ComputerName) {
            Invoke-Command -ComputerName $ComputerName -ScriptBlock $StartScript -ArgumentList $Name
        }
        else {
            & $StartScript -Name $Name
        }
    }
}
