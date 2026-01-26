# Roadmap

## Vision

The Hyper-V Self-Service Portal aims to be a complete lab management solution, enabling teams to rapidly provision, manage, and decommission Hyper-V virtual machines through an intuitive web interface.

---

## Current State (v0.1 - MVP)

### ✅ Completed

- [x] **Multi-host Architecture** - Support for multiple Hyper-V hosts
- [x] **Host Management** - Add, edit, delete, enable/disable hosts
- [x] **Host Discovery** - Scan resources, VMs, storage, and switches
- [x] **Host Detail UI** - Rich visualization of discovered data
- [x] **VM Catalog** - Hardcoded catalog items available
- [x] **VM Deployment** - Basic deploy from catalog
- [x] **VM Control** - Start, stop, delete operations
- [x] **Background Jobs** - Hangfire for async operations
- [x] **PowerShell Automation** - Module for Hyper-V operations

---

## Phase 1: Core Features (v0.2)

### 🔲 Catalog Management
- [ ] Admin UI for managing catalog items
- [ ] CRUD operations for catalogs
- [ ] Enable/disable catalog items
- [ ] Image library management

### 🔲 Improved VM Management
- [ ] VM detail page with real-time status
- [ ] Console access (VNC/RDP gateway)
- [ ] VM extension (renew lease)
- [ ] Bulk operations

### 🔲 User Management
- [ ] Windows Authentication integration
- [ ] Role-based access (Admin, User)
- [ ] User quotas

---

## Phase 2: Enterprise Features (v0.3)

### 🔲 Scheduling & Policies
- [ ] VM expiration policies
- [ ] Scheduled startup/shutdown
- [ ] Auto-cleanup of expired VMs
- [ ] Resource quotas per user/team

### 🔲 Notifications
- [ ] Email notifications (expiring VMs, job status)
- [ ] Teams/Slack webhooks
- [ ] In-app notifications

### 🔲 Reporting
- [ ] Usage statistics dashboard
- [ ] Resource utilization trends
- [ ] Audit logging

---

## Phase 3: Advanced Features (v1.0)

### 🔲 Templates & Sysprep
- [ ] Template creation from running VM
- [ ] Sysprep automation
- [ ] Answer file support

### 🔲 Networking
- [ ] VLAN assignment per deployment
- [ ] Network isolation options
- [ ] DHCP integration for IP display

### 🔲 Storage
- [ ] Thin vs thick provisioning options
- [ ] Storage placement policies
- [ ] VHD library management UI

### 🔲 High Availability
- [ ] Host affinity rules
- [ ] Load balancing across hosts
- [ ] Failover awareness

---

## Future Considerations

- **Azure Arc Integration** - Hybrid cloud management
- **Kubernetes on Hyper-V** - Container lab support
- **Cost Tracking** - Chargeback/showback
- **API Keys** - Programmatic access for automation
- **Mobile App** - VM management on the go

---

## Contributing

Feature requests and contributions welcome! Please:
1. Check existing issues/roadmap
2. Open an issue for discussion
3. Submit PR with tests

---

## Version History

| Version | Date | Highlights |
|---------|------|------------|
| v0.1 | 2026-01 | Initial MVP with host discovery |
