function New-LabVM {
    <#
    .SYNOPSIS
        Provisions a new Lab VM based on a catalog definition.
    .DESCRIPTION
        Creates a new VM using a differencing disk off the base image.
        Configures CPU, RAM, and Network VLAN.
    .PARAMETER Name
        The name of the VM to create.
    .PARAMETER CatalogItem
        A hashtable or object containing the catalog definition.
    .PARAMETER ComputerName
        Optional. The Hyper-V host to create the VM on. If not specified, runs locally.
    .PARAMETER Path
        The root path where VMs store their disks.
    .EXAMPLE
        New-LabVM -Name "DevBox-01" -CatalogItem $catalog -ComputerName "hyperv01"
    #>
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [string]$Name,

        [Parameter(Mandatory = $true)]
        [hashtable]$CatalogItem,

        [Parameter(Mandatory = $false)]
        [string]$ComputerName,

        [Parameter(Mandatory = $false)]
        [string]$Path = "C:\Hyper-V\LabVMs"
    )

    process {
        Write-Verbose "Starting provisioning for VM: $Name"

        # Build the script block for VM creation
        $CreateVMScript = {
            param($Name, $CatalogItem, $Path)
            
            # 0. Validation
            if (Get-VM -Name $Name -ErrorAction SilentlyContinue) {
                throw "VM '$Name' already exists."
            }

            # Ensure directory exists
            $VMPath = Join-Path -Path $Path -ChildPath $Name
            if (-not (Test-Path $VMPath)) {
                New-Item -Path $VMPath -ItemType Directory -Force | Out-Null
            }

            try {
                # 1. Disk Setup (Differencing Disk)
                $BaseImage = $CatalogItem.storageProfile.baseImageVhdPath
                if (-not (Test-Path $BaseImage)) {
                    throw "Base image not found at: $BaseImage"
                }

                $OsDiskPath = Join-Path -Path $VMPath -ChildPath "$Name-OS.vhdx"
                
                Write-Verbose "Creating differencing disk at $OsDiskPath..."
                New-VHD -Path $OsDiskPath -ParentPath $BaseImage -Differencing -ErrorAction Stop | Out-Null

                # 2. Create VM
                $Generation = if ($CatalogItem.hardwareProfile.generation) { $CatalogItem.hardwareProfile.generation } else { 2 }
                $MemoryStartup = $CatalogItem.hardwareProfile.memoryStartupBytes

                Write-Verbose "Creating VM object..."
                New-VM -Name $Name `
                    -MemoryStartupBytes $MemoryStartup `
                    -VHDPath $OsDiskPath `
                    -Path $Path `
                    -Generation $Generation `
                    -SwitchName $CatalogItem.networkProfile.vSwitchName `
                    -ErrorAction Stop | Out-Null

                # 3. Configure Hardware
                $ProcessorCount = $CatalogItem.hardwareProfile.vCpuCount
                Set-VMProcessor -VMName $Name -Count $ProcessorCount -ErrorAction Stop

                if ($CatalogItem.hardwareProfile.dynamicMemoryEnabled) {
                    Set-VMMemory -VMName $Name -DynamicMemoryEnabled $true -ErrorAction Stop
                }

                # 4. Networking
                if ($CatalogItem.networkProfile.vlanId) {
                    $VlanId = $CatalogItem.networkProfile.vlanId
                    Write-Verbose "Setting VLAN ID: $VlanId"
                    Set-VMNetworkAdapterVlan -VMName $Name -Access -VlanId $VlanId -ErrorAction Stop
                }

                # 5. Metadata
                $Meta = @{
                    CreatedBy   = "HyperV.SelfService"
                    CreatedDate = (Get-Date)
                    CatalogId   = $CatalogItem.id
                }
                $Meta | ConvertTo-Json | Set-Content (Join-Path $VMPath "metadata.json")

                Write-Host "Successfully provisioned VM: $Name"
                return @{ Success = $true; Name = $Name }
            }
            catch {
                Write-Error "Failed to provision VM '$Name': $_"
                # Cleanup
                if (Get-VM -Name $Name -ErrorAction SilentlyContinue) {
                    Remove-VM -Name $Name -Force -ErrorAction SilentlyContinue
                }
                throw $_
            }
        }

        # Execute locally or remotely
        if ($ComputerName) {
            Write-Verbose "Executing on remote host: $ComputerName"
            Invoke-Command -ComputerName $ComputerName -ScriptBlock $CreateVMScript -ArgumentList $Name, $CatalogItem, $Path
        }
        else {
            Write-Verbose "Executing locally"
            & $CreateVMScript -Name $Name -CatalogItem $CatalogItem -Path $Path
        }
    }
}
