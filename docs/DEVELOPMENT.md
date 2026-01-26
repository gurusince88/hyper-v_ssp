# Development Guide

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PowerShell 7+](https://github.com/PowerShell/PowerShell/releases)
- Windows 10/11 or Windows Server with Hyper-V enabled
- Visual Studio 2022, VS Code, or Cursor

---

## Getting Started

### 1. Clone Repository

```powershell
git clone https://github.com/your-org/hyper-v_ssp.git
cd hyper-v_ssp
```

### 2. Restore Dependencies

```powershell
dotnet restore src/HyperV.SelfService.slnx
```

### 3. Run the Application

Open **two terminals**:

**Terminal 1 - API + Worker:**
```powershell
cd src/HyperV.SelfService.Api
dotnet run --launch-profile http
```

**Terminal 2 - Web Frontend:**
```powershell
cd src/HyperV.SelfService.Web
dotnet run --launch-profile http
```

### 4. Access the Application

| Service | URL |
|---------|-----|
| Web UI | http://localhost:5174 |
| API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| Hangfire | http://localhost:5000/hangfire |

---

## Project Structure

```
src/
├── HyperV.SelfService.Api/
│   ├── Program.cs              # API endpoints & Hangfire config
│   └── appsettings.json
│
├── HyperV.SelfService.Web/
│   ├── Program.cs              # Blazor Server setup
│   ├── Components/
│   │   ├── Layout/             # NavMenu, MainLayout
│   │   └── Pages/              # Razor pages
│   ├── Services/
│   │   └── VmService.cs        # API client
│   └── wwwroot/                # Static assets
│
├── HyperV.SelfService.Worker/
│   ├── Jobs/
│   │   └── VmJobs.cs           # Background job definitions
│   └── Services/
│       └── PowerShellService.cs # PowerShell execution
│
├── HyperV.SelfService.Automation/
│   ├── Public/                 # Exported functions
│   │   ├── Get-LabHostDiscovery.ps1
│   │   ├── New-LabVM.ps1
│   │   └── ...
│   └── Private/                # Internal helpers
│
└── HyperV.SelfService.Shared/
    ├── Models.cs               # All data models
    └── AppDbContext.cs         # EF Core context
```

---

## Database

The app uses **SQLite** with EF Core. The database is auto-created on first run.

**Location:** `src/HyperV.SelfService.Worker/HyperVSelfService.db`

### Reset Database

```powershell
Remove-Item src/HyperV.SelfService.Worker/HyperVSelfService.db -ErrorAction SilentlyContinue
```

### View Data

Use [DB Browser for SQLite](https://sqlitebrowser.org/) or VS Code extension.

---

## PowerShell Module

The automation module is in `src/HyperV.SelfService.Automation/`.

### Import Manually

```powershell
Import-Module .\src\HyperV.SelfService.Automation\HyperV.SelfService.Automation.psd1 -Force
```

### Test Functions

```powershell
# Test local discovery
Get-LabHostDiscovery -ComputerName 'localhost'

# Test remote host
Test-LabHost -ComputerName 'hv-host-01.lab.local'
```

---

## Debugging

### VS Code / Cursor

1. Open workspace at `c:\Users\jbrad\dev\hyper-v_ssp`
2. Use the Run and Debug panel (F5)
3. Select appropriate launch configuration

### Hot Reload

Both projects support hot reload:
```powershell
dotnet watch run --launch-profile http
```

---

## Testing

### Run Tests

```powershell
dotnet test src/HyperV.SelfService.slnx
```

### Test API Manually

```powershell
# List hosts
Invoke-RestMethod http://localhost:5000/api/hosts

# Trigger discovery
Invoke-RestMethod http://localhost:5000/api/hosts/1/discover -Method Post
```

---

## Common Tasks

### Add a New API Endpoint

1. Edit `src/HyperV.SelfService.Api/Program.cs`
2. Add new `app.MapXxx()` call

### Add a New Page

1. Create `src/HyperV.SelfService.Web/Components/Pages/NewPage.razor`
2. Add route with `@page "/new-page"`
3. Add nav link in `NavMenu.razor`

### Add a New PowerShell Function

1. Create `src/HyperV.SelfService.Automation/Public/Verb-Noun.ps1`
2. Export in `.psd1` file

### Add a New Background Job

1. Add method to `VmJobs.cs`
2. Enqueue from API: `jobClient.Enqueue<VmJobs>(j => j.NewMethod(...))`
