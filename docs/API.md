# API Reference

Base URL: `http://localhost:5000`

> [!TIP]
> Interactive documentation available at [Swagger UI](http://localhost:5000/swagger)

---

## Catalog Endpoints

### GET /api/catalog

Returns available VM templates.

**Response:**
```json
[
  {
    "id": "cat-001",
    "name": "Windows 11 Dev",
    "description": "Gen2, 4GB RAM",
    "isEnabled": true,
    "hardwareProfile": { "vCpuCount": 2, "memoryStartupBytes": 4294967296 },
    "storageProfile": { "baseImageVhdPath": "C:\\Library\\Images\\Win11.vhdx" },
    "networkProfile": { "vSwitchName": "Default Switch" }
  }
]
```

---

## Deployment Endpoints

### POST /api/deploy

Deploy a new VM from catalog.

| Parameter | Type | Description |
|-----------|------|-------------|
| `catalogId` | string | Catalog item ID |
| `vmName` | string | Name for the new VM |
| `hostId` | int? | Target host (optional) |

**Response:**
```json
{ "jobStatus": "Queued", "vmId": 1, "host": "HV-HOST-01" }
```

---

## VM Endpoints

### GET /api/vms

List all managed VMs.

### POST /api/vms/{id}/control

Control VM power state.

| Parameter | Type | Values |
|-----------|------|--------|
| `action` | string | `start`, `stop`, `delete` |

---

## Host Endpoints

### GET /api/hosts

List all Hyper-V hosts.

### GET /api/hosts/{id}

Get single host details.

### POST /api/hosts

Add a new host.

**Body:**
```json
{
  "name": "HV-Host-01",
  "hostname": "hv-host-01.lab.local",
  "vmStoragePath": "C:\\Hyper-V\\LabVMs",
  "vhdLibraryPath": "C:\\Library\\Images"
}
```

### PUT /api/hosts/{id}

Update host configuration.

### DELETE /api/hosts/{id}

Remove a host.

### POST /api/hosts/{id}/test

Test host connectivity. Returns `{ "status": "TestQueued" }`.

---

## Discovery Endpoints

### POST /api/hosts/{id}/discover

Trigger host discovery scan.

**Response:**
```json
{ "status": "DiscoveryQueued" }
```

### GET /api/hosts/{id}/resources

Get host compute resources.

**Response:**
```json
{
  "hostId": 1,
  "logicalProcessors": 16,
  "totalMemoryBytes": 68719476736,
  "availableMemoryBytes": 34359738368,
  "processorName": "Intel Xeon...",
  "runningVMCount": 5,
  "totalVMCount": 12
}
```

### GET /api/hosts/{id}/storage

Get host storage volumes.

### GET /api/hosts/{id}/switches

Get host virtual switches.

### GET /api/hosts/{id}/vms

Get discovered VMs on host.

---

## Utility Endpoints

### GET /api/switches

Get virtual switches for deployment.

| Parameter | Type | Description |
|-----------|------|-------------|
| `hostId` | int? | Filter by host (optional) |

---

## Hangfire Dashboard

Job monitoring: [http://localhost:5000/hangfire](http://localhost:5000/hangfire)
