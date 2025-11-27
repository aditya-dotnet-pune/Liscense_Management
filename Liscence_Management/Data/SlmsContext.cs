using Microsoft.EntityFrameworkCore;
using Slms.Api.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Slms.Api.Data
{
    public class SlmsContext : DbContext
    {
        public SlmsContext(DbContextOptions<SlmsContext> options) : base(options)
        {
        }

        public DbSet<License> Licenses => Set<License>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Installation> Installations => Set<Installation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<License>()
                .Property(l => l.Cost)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Installation>()
                .HasOne(i => i.Device)
                .WithMany(d => d.Installations)
                .HasForeignKey(i => i.DeviceId);

            modelBuilder.Entity<Installation>()
                .HasOne(i => i.License)
                .WithMany(l => l.Installations)
                .HasForeignKey(i => i.LicenseId);
        }
    }
}
