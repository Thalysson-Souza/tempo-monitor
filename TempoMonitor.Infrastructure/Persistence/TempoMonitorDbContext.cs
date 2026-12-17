using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TempoMonitor.Domain.Entities;
using TempoMonitor.Infrastructure.Identity;

namespace TempoMonitor.Infrastructure.Persistence;

public class TempoMonitorDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public TempoMonitorDbContext(DbContextOptions<TempoMonitorDbContext> options) : base(options)
    {
    }

    public DbSet<Location> Locations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TempoMonitorDbContext).Assembly);
    }
}