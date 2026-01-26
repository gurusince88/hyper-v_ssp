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

## Cursor IDE Setup

This project includes configuration files for optimal development experience in Cursor (or VS Code).

### Initial Setup

1. **Install Required Extensions**
   - **C# Dev Kit** (Microsoft) - Full C# language support
   - **.NET Extension Pack** - Additional .NET development tools
   - **Blazor** - Razor syntax highlighting and IntelliSense
   - **PowerShell** - For automation module development

2. **Open the Workspace**
   ```powershell
   # Open Cursor in the project root
   cursor .
   # Or open the src folder directly
   cursor src
   ```

3. **Restore Dependencies**
   ```powershell
   dotnet restore src/HyperV.SelfService.slnx
   ```

4. **Build the Solution**
   ```powershell
   dotnet build src/HyperV.SelfService.slnx
   ```

### Configuration Files

The following configuration files are included in the repository:

#### `.vscode/settings.json`
- Excludes `bin/` and `obj/` folders from file explorer
- Sets default solution path
- Configures formatters for C# and Razor files
- Enables format on save

#### `.vscode/launch.json`
- **API** - Debug the API project
- **Web** - Debug the Web project
- **API + Web** - Debug both projects simultaneously (compound launch)

**Usage:**
1. Press `F5` or open Run and Debug panel (Ctrl+Shift+D)
2. Select configuration from dropdown
3. Click Start Debugging

#### `.vscode/tasks.json`
Pre-configured build tasks:
- `build-api` - Build API project
- `build-web` - Build Web project
- `build-all` - Build both projects
- `watch-api` - Run API with hot reload
- `watch-web` - Run Web with hot reload
- `restore` - Restore NuGet packages

**Usage:**
- Press `Ctrl+Shift+P` → "Tasks: Run Task" → Select task

#### `.cursorrules`
AI coding assistant rules that guide Cursor's Composer and Chat:
- Architecture patterns
- Code style guidelines
- Component conventions
- API design principles

### Using Cursor Composer (Agent Mode)

**When to Use Composer:**
- Multi-file changes (e.g., creating wizard components + API endpoints)
- Refactoring across multiple projects
- Implementing features that span multiple layers
- Following the development plan

**When to Use Chat:**
- Quick questions about code
- Single-file edits
- Debugging help
- Code explanations

**Best Practices:**
1. Use Composer for planned feature work (wizard, network management, etc.)
2. Reference specific files in your requests
3. Review changes before accepting
4. Test after each major change

### Debugging

**Method 1: Launch Configuration**
1. Set breakpoints in your code (F9)
2. Press `F5` or select "Run and Debug" from sidebar
3. Choose "API", "Web", or "API + Web"
4. Application starts with debugger attached

**Method 2: Terminal + Attach**
1. Run application in terminal: `dotnet run`
2. In Cursor: Run → "Attach to .NET Process"
3. Select the running process

**Method 3: Hot Reload (No Debugger)**
```powershell
# Terminal 1
cd src/HyperV.SelfService.Api
dotnet watch run

# Terminal 2
cd src/HyperV.SelfService.Web
dotnet watch run
```

### Terminal Setup

Recommended terminal configuration for development:

**Terminal 1 - API:**
```powershell
cd src/HyperV.SelfService.Api
dotnet watch run --launch-profile http
```

**Terminal 2 - Web:**
```powershell
cd src/HyperV.SelfService.Web
dotnet watch run --launch-profile http
```

**Terminal 3 - PowerShell (for testing automation):**
```powershell
# Import module for testing
Import-Module .\src\HyperV.SelfService.Automation\HyperV.SelfService.Automation.psd1 -Force
```

### Setting Up Cursor for Future Projects

To replicate this setup for a new .NET project:

1. **Create `.vscode` folder** in project root
2. **Copy configuration files:**
   - `.vscode/settings.json` - Adjust `dotnet.defaultSolution` path
   - `.vscode/launch.json` - Update program paths and project names
   - `.vscode/tasks.json` - Update project paths
3. **Create `.cursorrules`** - Customize for your project's patterns
4. **Install extensions** - C# Dev Kit, .NET Extension Pack, Blazor (if applicable)

**Quick Template:**
```json
// .vscode/settings.json
{
  "files.exclude": {
    "**/bin": true,
    "**/obj": true
  },
  "dotnet.defaultSolution": "path/to/your.slnx"
}
```

### Troubleshooting

**Issue: IntelliSense not working**
- Ensure C# Dev Kit extension is installed
- Run: `dotnet restore`
- Reload window: `Ctrl+Shift+P` → "Developer: Reload Window"

**Issue: Breakpoints not hitting**
- Verify you're using the "Debug" configuration (not Release)
- Check that `preLaunchTask` in launch.json matches a task in tasks.json
- Ensure the project builds successfully

**Issue: Razor syntax highlighting missing**
- Install Blazor extension
- Check file association: `"files.associations": { "*.razor": "razor" }`

**Issue: Tasks not found**
- Verify `.vscode/tasks.json` exists
- Check task labels match what you're trying to run
- Use `Ctrl+Shift+P` → "Tasks: Run Task" to see available tasks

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
