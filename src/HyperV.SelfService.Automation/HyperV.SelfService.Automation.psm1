# HyperV.SelfService.Automation.psm1

$PublicFunctions = Get-ChildItem -Path "$PSScriptRoot\Public\*.ps1"
foreach ($file in $PublicFunctions) {
    . $file.FullName
}
