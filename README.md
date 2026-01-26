# Hyper-V Self-Service Portal

A web-based self-service portal for managing Hyper-V virtual machines across multiple hosts.

## Features

- 🖥️ **VM Catalog** - Deploy VMs from pre-configured templates
- 🔄 **Lifecycle Management** - Start, stop, and delete VMs
- 🏠 **Multi-Host Support** - Manage VMs across multiple Hyper-V hosts
- 🔍 **Host Discovery** - Auto-discover resources, VMs, storage, and switches
- ⏰ **Background Jobs** - Async operations with Hangfire

## Quick Start

```powershell
# Terminal 1: API
cd src/HyperV.SelfService.Api
dotnet run --launch-profile http

# Terminal 2: Web
cd src/HyperV.SelfService.Web  
dotnet run --launch-profile http
```

Open http://localhost:5174

## Documentation

See [docs/README.md](docs/README.md) for full documentation:
- [Architecture](docs/ARCHITECTURE.md)
- [Development Guide](docs/DEVELOPMENT.md)
- [Cursor Setup Guide](docs/CURSOR_SETUP.md) - IDE configuration and best practices
- [API Reference](docs/API.md)
- [Roadmap](docs/ROADMAP.md)
