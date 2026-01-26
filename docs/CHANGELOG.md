# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [Unreleased]

### Added
- Documentation folder with architecture, API, and development guides

---

## [0.1.0] - 2026-01-25

### Added
- **Multi-Host Support**
  - Host management (add, edit, delete, enable/disable)
  - Host discovery with resources, storage, switches, and VMs
  - Host detail page with rich UI visualization

- **Core Infrastructure**
  - Blazor Server web frontend
  - REST API with Minimal APIs
  - Hangfire background job processing
  - SQLite database with EF Core
  - PowerShell automation module

- **VM Management**
  - Catalog-based deployment
  - VM lifecycle control (start, stop, delete)
  - Host assignment during deploy

- **PowerShell Functions**
  - `Get-LabHostDiscovery` - Full host scan
  - `Get-LabHostInfo` - Basic host info
  - `Get-LabVMStatus` - VM status
  - `New-LabVM` - Create VM
  - `Start-LabVM` / `Stop-LabVM` - Power operations
  - `Remove-LabVM` - Delete VM
  - `Test-LabHost` - Connectivity test
