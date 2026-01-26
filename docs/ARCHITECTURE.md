# Architecture

## System Overview

The Hyper-V Self-Service Portal follows a multi-tier architecture with clear separation of concerns.

```
┌─────────────────────────────────────────────────────────────┐
│                      Browser (User)                          │
└─────────────────────────┬───────────────────────────────────┘
                          │ HTTP/SignalR
┌─────────────────────────▼───────────────────────────────────┐
│              HyperV.SelfService.Web (Blazor Server)          │
│              Port: 5174                                      │
└─────────────────────────┬───────────────────────────────────┘
                          │ HTTP (REST)
┌─────────────────────────▼───────────────────────────────────┐
│              HyperV.SelfService.Api (Minimal API)            │
│              Port: 5000 | Swagger, Hangfire Dashboard        │
└───────────────┬─────────────────────┬───────────────────────┘
                │                     │
    ┌───────────▼───────────┐  ┌──────▼──────────────────────┐
    │   SQLite Database     │  │  Hangfire (Background Jobs)  │
    │   (EF Core)           │  │                              │
    └───────────────────────┘  └──────────────┬───────────────┘
                                              │
                               ┌──────────────▼───────────────┐
                               │  HyperV.SelfService.Worker    │
                               │  (PowerShellService)          │
                               └──────────────┬───────────────┘
                                              │ PowerShell
                               ┌──────────────▼───────────────┐
                               │  HyperV.SelfService.Automation│
                               │  (PowerShell Module)          │
                               └──────────────┬───────────────┘
                                              │ WinRM/Local
                               ┌──────────────▼───────────────┐
                               │      Hyper-V Hosts            │
                               └───────────────────────────────┘
```

---

## Component Details

### 1. HyperV.SelfService.Web

**Blazor Server frontend** providing the user interface.

| Path | Component | Description |
|------|-----------|-------------|
| `/` | `Home.razor` | Dashboard / My VMs |
| `/deploy` | `Deploy.razor` | VM deployment wizard |
| `/hosts` | `Hosts.razor` | Host management list |
| `/hosts/{id}` | `HostDetail.razor` | Host detail with discovery |

**Key Services:**
- `VmService` - HTTP client wrapper for API calls

---

### 2. HyperV.SelfService.Api

**REST API** layer with Hangfire integration.

**Endpoint Groups:**
| Prefix | Purpose |
|--------|---------|
| `/api/catalog` | VM templates |
| `/api/deploy` | Deploy new VMs |
| `/api/vms` | VM CRUD & control |
| `/api/hosts` | Host CRUD & discovery |
| `/api/switches` | Virtual switches |

**Integrations:**
- **Swagger** - `/swagger` for API documentation
- **Hangfire** - `/hangfire` for job monitoring

---

### 3. HyperV.SelfService.Worker

**Background job processing** using Hangfire.

**Job Types (`VmJobs.cs`):**
| Job | Trigger | Purpose |
|-----|---------|---------|
| `ProvisionVm` | Deploy request | Create VM via PowerShell |
| `StartVm` / `StopVm` | Control request | VM power operations |
| `DeleteVm` | Delete request | Remove VM |
| `TestHost` | Test connection | Validate host connectivity |
| `DiscoverHost` | Discovery request | Scan host resources |

**PowerShellService** invokes the automation module using PowerShell SDK.

---

### 4. HyperV.SelfService.Automation

**PowerShell module** for Hyper-V operations.

| Function | Purpose |
|----------|---------|
| `Get-LabHostDiscovery` | Full host scan (resources, VMs, storage, switches) |
| `Get-LabHostInfo` | Basic host info |
| `Get-LabVMStatus` | VM status |
| `New-LabVM` | Create VM from template |
| `Start-LabVM` / `Stop-LabVM` | Power operations |
| `Remove-LabVM` | Delete VM |
| `Test-LabHost` | Test connectivity |

---

### 5. HyperV.SelfService.Shared

**Shared library** containing:

**Data Models:**
- `CatalogItem`, `HardwareProfile`, `StorageProfile`, `NetworkProfile`
- `LabVm` - Managed VM entity
- `HyperVHost` - Host configuration
- `HostResources`, `VirtualSwitch`, `StorageVolume`, `DiscoveredVM`

**Database:**
- `AppDbContext` - EF Core SQLite context

---

## Data Flow Examples

### VM Deployment

```
1. User selects catalog item → Deploy.razor
2. POST /api/deploy         → Api queues Hangfire job
3. VmJobs.ProvisionVm       → Worker executes
4. PowerShellService        → Invokes New-LabVM
5. New-LabVM.ps1            → Creates VM on Hyper-V host
6. Job updates DB           → Status: Active
7. UI polls for status      → Shows success
```

### Host Discovery

```
1. User clicks "Discover"   → HostDetail.razor
2. POST /api/hosts/{id}/discover → Api queues job
3. VmJobs.DiscoverHost      → Worker executes
4. Get-LabHostDiscovery     → Returns JSON payload
5. Data saved to:
   - HostResources, VirtualSwitches, StorageVolumes, DiscoveredVMs
6. UI refreshes             → Shows discovered data
```

---

## Database Schema

```mermaid
erDiagram
    HyperVHost ||--o{ LabVm : hosts
    HyperVHost ||--o{ VirtualSwitch : has
    HyperVHost ||--o{ StorageVolume : has
    HyperVHost ||--o{ DiscoveredVM : discovered
    HyperVHost ||--o| HostResources : resources
    LabVm ||--o| DiscoveredVM : linked
```

---

## Configuration

### Api (`appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=HyperVSelfService.db"
  }
}
```

### Web (`appsettings.json`)
```json
{
  "ApiUrl": "http://localhost:5000"
}
```
