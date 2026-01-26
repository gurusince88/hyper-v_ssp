# Hyper-V Self-Service Portal Documentation

Welcome to the documentation for the Hyper-V Self-Service Portal (SSP). This application enables users to deploy and manage Hyper-V virtual machines through a self-service web interface.

## Quick Links

| Document | Description |
|----------|-------------|
| [Architecture](./ARCHITECTURE.md) | System design, components, and data flow |
| [Development Guide](./DEVELOPMENT.md) | Setup, building, and debugging |
| [Cursor Setup Guide](./CURSOR_SETUP.md) | IDE configuration and best practices |
| [API Reference](./API.md) | REST endpoints and usage |
| [Roadmap](./ROADMAP.md) | Feature roadmap and vision |
| [Changelog](./CHANGELOG.md) | Version history |

## Project Overview

**Hyper-V SSP** is a self-service portal that allows users to:
- Browse a VM catalog and deploy pre-configured VMs
- Manage VM lifecycle (start, stop, delete)
- Monitor Hyper-V hosts and discovered VMs
- Track resource usage across hosts

## Technology Stack

| Component | Technology |
|-----------|------------|
| Web Frontend | Blazor Server (.NET 9) |
| API | ASP.NET Core Minimal APIs |
| Background Jobs | Hangfire |
| Automation | PowerShell Module |
| Database | SQLite (EF Core) |

## Solution Structure

```
src/
├── HyperV.SelfService.Api/        # REST API + Hangfire dashboard
├── HyperV.SelfService.Web/        # Blazor Server frontend
├── HyperV.SelfService.Worker/     # Background job services
├── HyperV.SelfService.Automation/ # PowerShell automation module
└── HyperV.SelfService.Shared/     # Shared models & DbContext
```

## Getting Started

See [Development Guide](./DEVELOPMENT.md) for full setup instructions.

### Quick Start

```powershell
# Terminal 1: Start API
cd src/HyperV.SelfService.Api
dotnet run --launch-profile http

# Terminal 2: Start Web Frontend
cd src/HyperV.SelfService.Web
dotnet run --launch-profile http
```

- **API**: http://localhost:5000 • [Swagger UI](http://localhost:5000/swagger) • [Hangfire](http://localhost:5000/hangfire)
- **Web**: http://localhost:5174

## License

MIT License - see [LICENSE](../LICENSE)
