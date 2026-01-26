using HyperV.SelfService.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HyperV.SelfService.Shared.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<LabVm> LabVms { get; set; }
    public DbSet<HyperVHost> Hosts { get; set; }
    public DbSet<VirtualSwitch> VirtualSwitches { get; set; }
    public DbSet<StorageVolume> StorageVolumes { get; set; }
    public DbSet<DiscoveredVM> DiscoveredVMs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store HostResources as JSON in the Hosts table
        modelBuilder.Entity<HyperVHost>()
            .Property(h => h.Resources)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => v == null ? null : JsonSerializer.Deserialize<HostResources>(v, (JsonSerializerOptions?)null)
            );

        // Indexes for discovery lookups
        modelBuilder.Entity<VirtualSwitch>()
            .HasIndex(s => s.HostId);

        modelBuilder.Entity<StorageVolume>()
            .HasIndex(s => s.HostId);

        modelBuilder.Entity<DiscoveredVM>()
            .HasIndex(v => v.HostId);

        modelBuilder.Entity<DiscoveredVM>()
            .HasIndex(v => v.VMId);
    }
}
