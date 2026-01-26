---
name: Enhanced VM Creation & Network Management
overview: Transform the Hyper-V Self-Service Portal into an intuitive, user-friendly application with a wizard-style VM creation flow, visual feedback, network management capabilities, and catalog administration - making VM provisioning as easy as clicking through Hyper-V Manager.
todos: []
isProject: false
---

# Enhanced VM Creation & Network Management Plan

## Current State Analysis

**What Works:**

- Basic deployment flow (template → name → host → deploy)
- Multi-host support with discovery
- Background job processing
- PowerShell automation module

**Pain Points:**

- Hardcoded catalog (requires code changes to add templates)
- Basic form UI (no wizard, limited customization)
- No network switch management UI
- Limited real-time feedback during deployment
- No ability to customize hardware during deployment
- Basic error handling and validation

## Goals

1. **Wizard-Style VM Creation** - Step-by-step flow with visual feedback
2. **Network Management** - Create and manage virtual switches from UI
3. **Catalog Administration** - Full CRUD for templates without code changes
4. **Enhanced Customization** - Override hardware settings during deployment
5. **Better UX** - Real-time status, validation, error messages

---

## Phase 1: Enhanced VM Creation Wizard

### 1.1 Create Wizard Component Structure

**Files to Create:**

- `src/HyperV.SelfService.Web/Components/Pages/DeployWizard.razor` - Main wizard container
- `src/HyperV.SelfService.Web/Components/Wizard/StepIndicator.razor` - Progress indicator
- `src/HyperV.SelfService.Web/Components/Wizard/WizardStep.razor` - Reusable step wrapper

**Wizard Steps:**

1. **Template Selection** - Visual cards with previews
2. **VM Configuration** - Name, host selection, optional customization
3. **Hardware Customization** - Override CPU, RAM, disk size (optional)
4. **Network Configuration** - Switch selection, VLAN assignment
5. **Review & Deploy** - Summary with validation

### 1.2 Enhance Deploy API

**File:** `src/HyperV.SelfService.Api/Program.cs`

- Extend `/api/deploy` to accept optional hardware overrides
- Add validation for resource availability
- Return detailed job status immediately

### 1.3 Real-Time Status Updates

**Files to Modify:**

- `src/HyperV.SelfService.Web/Components/Pages/DeployWizard.razor`
- `src/HyperV.SelfService.Web/Services/VmService.cs`

- Add SignalR or polling for deployment progress
- Show step-by-step progress (Creating disk → Creating VM → Configuring hardware → Starting)

---

## Phase 2: Network Management

### 2.1 Virtual Switch Management UI

**Files to Create:**

- `src/HyperV.SelfService.Web/Components/Pages/Networks.razor` - Switch list page
- `src/HyperV.SelfService.Web/Components/Pages/NetworkDetail.razor` - Switch detail/edit
- `src/HyperV.SelfService.Web/Components/Networks/CreateSwitchModal.razor` - Create dialog

**Features:**

- List all switches across hosts
- Filter by host
- Create new switches (External, Internal, Private)
- View switch details (type, connected VMs, host)
- Delete switches (with safety checks)

### 2.2 Network Management API

**File:** `src/HyperV.SelfService.Api/Program.cs`

**New Endpoints:**

- `POST /api/networks` - Create switch
- `PUT /api/networks/{id}` - Update switch
- `DELETE /api/networks/{id}` - Delete switch
- `GET /api/networks/{id}/vms` - Get VMs connected to switch

### 2.3 PowerShell Functions

**Files to Create:**

- `src/HyperV.SelfService.Automation/Public/New-LabVirtualSwitch.ps1`
- `src/HyperV.SelfService.Automation/Public/Remove-LabVirtualSwitch.ps1`
- `src/HyperV.SelfService.Automation/Public/Get-LabVirtualSwitch.ps1`

### 2.4 Background Jobs

**File:** `src/HyperV.SelfService.Worker/Jobs/VmJobs.cs`

- Add `CreateVirtualSwitch` job
- Add `DeleteVirtualSwitch` job

---

## Phase 3: Catalog Management

### 3.1 Catalog Admin UI

**Files to Create:**

- `src/HyperV.SelfService.Web/Components/Pages/Catalog.razor` - Catalog list
- `src/HyperV.SelfService.Web/Components/Pages/CatalogEdit.razor` - Create/edit template
- `src/HyperV.SelfService.Web/Components/Catalog/ImageLibrary.razor` - Browse base images

**Features:**

- List all catalog items with enable/disable toggle
- Create new templates from UI
- Edit existing templates
- Image library browser (scan VhdLibraryPath from hosts)
- Template preview/details

### 3.2 Catalog API & Database

**Files to Modify:**

- `src/HyperV.SelfService.Shared/Models.cs` - Add `CatalogItem` to DbContext
- `src/HyperV.SelfService.Shared/AppDbContext.cs` - Add `DbSet<CatalogItem>`
- `src/HyperV.SelfService.Api/Program.cs` - Replace hardcoded catalog with DB queries

**New Endpoints:**

- `GET /api/catalog` - List all (migrate to DB)
- `POST /api/catalog` - Create template
- `PUT /api/catalog/{id}` - Update template
- `DELETE /api/catalog/{id}` - Delete template
- `POST /api/catalog/{id}/toggle` - Enable/disable

### 3.3 Image Discovery

**File:** `src/HyperV.SelfService.Automation/Public/Get-LabImageLibrary.ps1`

- Scan VhdLibraryPath on hosts
- Return available base images with metadata

---

## Phase 4: Enhanced VM Management

### 4.1 VM Detail Page

**Files to Create:**

- `src/HyperV.SelfService.Web/Components/Pages/VmDetail.razor`

**Features:**

- Real-time status (CPU, memory, uptime)
- Network adapters with IP addresses
- Console access button (placeholder for future RDP/VNC)
- Power controls (start, stop, restart)
- Edit hardware (CPU, RAM)
- Delete with confirmation

### 4.2 Enhanced Home Dashboard

**File:** `src/HyperV.SelfService.Web/Components/Pages/Home.razor`

**Improvements:**

- Card-based layout instead of table
- Quick actions (start/stop) from list
- Status badges with colors
- Resource usage indicators
- Filter/search capabilities

---

## Phase 5: UI/UX Enhancements

### 5.1 Modern Design System

**Files to Modify:**

- `src/HyperV.SelfService.Web/wwwroot/app.css`
- `src/HyperV.SelfService.Web/Components/Layout/MainLayout.razor`

**Improvements:**

- Consistent color scheme and spacing
- Loading states and skeletons
- Toast notifications for actions
- Confirmation dialogs
- Form validation with inline errors

### 5.2 Navigation Updates

**File:** `src/HyperV.SelfService.Web/Components/Layout/NavMenu.razor`

**New Menu Items:**

- Dashboard (Home)
- Deploy VM (Wizard)
- My VMs
- Hosts
- Networks
- Catalog (Admin)

---

## Implementation Order

1. **Week 1:** Catalog Management (Phase 3) - Foundation for templates
2. **Week 2:** Network Management (Phase 2) - Enable switch creation
3. **Week 3:** VM Creation Wizard (Phase 1) - Improved deployment UX
4. **Week 4:** VM Detail & Dashboard (Phase 4) - Better management
5. **Week 5:** UI Polish (Phase 5) - Final touches

---

## Technical Considerations

### Database Migration

- Add `CatalogItems` table
- Migration script for existing hardcoded catalog
- Seed data for initial templates

### Validation

- Resource availability checks (CPU, memory, disk)
- VM name uniqueness across hosts
- Network switch availability per host
- Base image path validation

### Error Handling

- User-friendly error messages
- Retry mechanisms for failed jobs
- Cleanup on deployment failure

### Performance

- Lazy loading for large lists
- Caching for host discovery data
- Efficient polling for status updates

---

## Cursor Setup Instructions

### 1. Install Extensions

- **C# Dev Kit** (Microsoft) - Full C# support
- **.NET Extension Pack** - Additional .NET tools
- **Blazor** - Razor syntax highlighting

### 2. Configure Launch Settings

- Use existing `launchSettings.json` files
- Set up compound launch for API + Web
- Configure debugger for both projects

### 3. Recommended Settings

```json
{
  "files.exclude": {
    "**/bin": true,
    "**/obj": true
  },
  "dotnet.defaultSolution": "src/HyperV.SelfService.slnx"
}
```

### 4. Terminal Setup

- Use PowerShell 7+ for automation testing
- Configure multiple terminals for API/Web/Worker

---

## Success Metrics

- **VM Creation Time:** < 2 minutes from start to running
- **User Satisfaction:**** Intuitive without training
- **Error Rate:** < 5% deployment failures
- **Feature Completeness:** All Hyper-V Manager core features accessible via UI