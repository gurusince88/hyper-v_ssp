function Test-LabHost {
    <#
    .SYNOPSIS
        Tests connectivity and Hyper-V availability on a host.
    .PARAMETER ComputerName
        The hostname or IP of the Hyper-V host. Use "localhost" or "." for local.
    .EXAMPLE
        Test-LabHost -ComputerName "hyperv01.domain.local"
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$ComputerName
    )

    process {
        $Result = [PSCustomObject]@{
            ComputerName    = $ComputerName
            Reachable       = $false
            HyperVInstalled = $false
            HyperVRunning   = $false
            ErrorMessage    = $null
        }

        try {
            # Check if local
            $IsLocal = ($ComputerName -eq 'localhost') -or 
            ($ComputerName -eq '.') -or 
            ($ComputerName -eq $env:COMPUTERNAME) -or
            ($ComputerName -eq '127.0.0.1')

            if ($IsLocal) {
                # Local check - no remoting needed
                $Result.Reachable = $true
                
                $Service = Get-Service -Name vmms -ErrorAction SilentlyContinue
                $Result.HyperVInstalled = ($null -ne $Service)
                $Result.HyperVRunning = ($Service.Status -eq 'Running')
            }
            else {
                # Remote check
                if (-not (Test-Connection -ComputerName $ComputerName -Count 1 -Quiet)) {
                    $Result.ErrorMessage = "Host not reachable via ping"
                    return $Result
                }
                $Result.Reachable = $true

                # Test WinRM / PowerShell Remoting
                $Session = New-PSSession -ComputerName $ComputerName -ErrorAction Stop
                
                # Check Hyper-V role
                $HyperVCheck = Invoke-Command -Session $Session -ScriptBlock {
                    $Service = Get-Service -Name vmms -ErrorAction SilentlyContinue
                    @{
                        Installed = ($null -ne $Service)
                        Running   = ($Service.Status -eq 'Running')
                    }
                }
                
                $Result.HyperVInstalled = $HyperVCheck.Installed
                $Result.HyperVRunning = $HyperVCheck.Running
                
                Remove-PSSession -Session $Session
            }
        }
        catch {
            $Result.ErrorMessage = $_.Exception.Message
        }

        return $Result
    }
}
