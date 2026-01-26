# Cursor IDE Setup Guide

Quick reference for setting up Cursor IDE for Hyper-V Self-Service Portal development.

## Quick Start

1. **Install Extensions**
   - C# Dev Kit (Microsoft)
   - .NET Extension Pack
   - Blazor
   - PowerShell

2. **Open Project**
   ```powershell
   cursor .
   ```

3. **Restore & Build**
   ```powershell
   dotnet restore src/HyperV.SelfService.slnx
   dotnet build src/HyperV.SelfService.slnx
   ```

4. **Start Debugging**
   - Press `F5`
   - Select "API + Web" configuration

---

## Configuration Files Overview

### `.vscode/settings.json`
- File exclusions (bin, obj)
- Default solution path
- Formatter settings
- Format on save

### `.vscode/launch.json`
Launch configurations:
- **API** - Debug API only
- **Web** - Debug Web only  
- **API + Web** - Debug both (recommended)

### `.vscode/tasks.json`
Build tasks:
- `build-api` / `build-web` / `build-all`
- `watch-api` / `watch-web` (hot reload)
- `restore` (NuGet restore)

### `.cursorrules`
AI assistant guidelines for:
- Architecture patterns
- Code style
- Component conventions

---

## Using Cursor Composer

**Composer (Agent Mode)** - Use for:
- Multi-file changes
- Feature implementation
- Refactoring across projects
- Following development plans

**Chat Mode** - Use for:
- Quick questions
- Single-file edits
- Code explanations
- Debugging help

**How to Use:**
1. Open Composer: `Ctrl+I` or click Composer icon
2. Describe what you want to build
3. Reference specific files if needed
4. Review changes before accepting
5. Test the changes

---

## Debugging Workflows

### Option 1: Launch Configuration (Recommended)
1. Set breakpoints (F9)
2. Press F5
3. Select "API + Web"
4. Debugger attaches automatically

### Option 2: Terminal + Attach
1. Run: `dotnet run` in terminal
2. Run → "Attach to .NET Process"
3. Select running process

### Option 3: Hot Reload (No Debugger)
```powershell
# Terminal 1
cd src/HyperV.SelfService.Api
dotnet watch run

# Terminal 2  
cd src/HyperV.SelfService.Web
dotnet watch run
```

---

## Terminal Setup

**Recommended 3-Terminal Setup:**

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

**Terminal 3 - PowerShell:**
```powershell
# For testing automation module
Import-Module .\src\HyperV.SelfService.Automation\HyperV.SelfService.Automation.psd1 -Force
```

---

## Replicating Setup for New Projects

### Step-by-Step

1. **Create `.vscode` folder** in project root

2. **Create `.vscode/settings.json`**
   ```json
   {
     "files.exclude": {
       "**/bin": true,
       "**/obj": true
     },
     "dotnet.defaultSolution": "path/to/your.slnx"
   }
   ```

3. **Create `.vscode/launch.json`**
   - Copy from this project
   - Update `program` paths
   - Update project names

4. **Create `.vscode/tasks.json`**
   - Copy from this project
   - Update project paths in `args`

5. **Create `.cursorrules`**
   - Copy from this project
   - Customize for your project patterns

6. **Install Extensions**
   - C# Dev Kit
   - .NET Extension Pack
   - Blazor (if using Blazor)

### Template Files

**Minimal `.vscode/settings.json`:**
```json
{
  "files.exclude": {
    "**/bin": true,
    "**/obj": true
  },
  "dotnet.defaultSolution": "src/YourSolution.slnx",
  "[csharp]": {
    "editor.formatOnSave": true
  }
}
```

**Minimal `.vscode/launch.json`:**
```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/src/YourProject/bin/Debug/net9.0/YourProject.dll",
      "args": [],
      "cwd": "${workspaceFolder}/src/YourProject"
    }
  ]
}
```

**Minimal `.vscode/tasks.json`:**
```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "build",
      "command": "dotnet",
      "type": "process",
      "args": ["build", "${workspaceFolder}/src/YourProject/YourProject.csproj"],
      "problemMatcher": "$msCompile"
    }
  ]
}
```

---

## Troubleshooting

### IntelliSense Not Working
- Install C# Dev Kit extension
- Run: `dotnet restore`
- Reload window: `Ctrl+Shift+P` → "Developer: Reload Window"

### Breakpoints Not Hitting
- Use Debug configuration (not Release)
- Verify `preLaunchTask` in launch.json
- Ensure project builds successfully

### Razor Syntax Issues
- Install Blazor extension
- Check file associations in settings.json

### Tasks Not Found
- Verify `.vscode/tasks.json` exists
- Check task labels match
- Use `Ctrl+Shift+P` → "Tasks: Run Task"

### Build Errors
- Run: `dotnet clean`
- Run: `dotnet restore`
- Run: `dotnet build` to see detailed errors

---

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Start Debugging | `F5` |
| Toggle Breakpoint | `F9` |
| Run Task | `Ctrl+Shift+P` → "Tasks: Run Task" |
| Open Composer | `Ctrl+I` |
| Reload Window | `Ctrl+Shift+P` → "Reload Window" |
| Format Document | `Shift+Alt+F` |
| Go to Definition | `F12` |
| Find References | `Shift+F12` |

---

## Best Practices

1. **Always restore packages** after pulling changes
2. **Use launch configurations** for debugging (not manual `dotnet run`)
3. **Set breakpoints before starting** debugger
4. **Use Composer for multi-file changes**, Chat for quick edits
5. **Review AI suggestions** before accepting
6. **Test after each major change**
7. **Keep `.vscode` folder in version control** (share with team)

---

## Additional Resources

- [C# Dev Kit Documentation](https://code.visualstudio.com/docs/languages/csharp)
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [Cursor Documentation](https://cursor.sh/docs)
- [.NET CLI Reference](https://learn.microsoft.com/en-us/dotnet/core/tools/)
