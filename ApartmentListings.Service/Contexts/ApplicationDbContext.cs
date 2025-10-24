using ApartmentListings.Service.Configs;
using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ApartmentListings.Service.Contexts
{
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets for all listing tables
    public DbSet<QuintoAndarListing> QuintoAndarListings { get; set; }
    public DbSet<RawListingLarimv> RawListingsLarimv { get; set; }
    public DbSet<RawListingQa> RawListingsQa { get; set; }
    public DbSet<RawListingSilvioXimenes> RawListingsSilvioXimenes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      // Apply all configurations
      modelBuilder.ApplyConfiguration(new QuintoAndarListingConfiguration());
      modelBuilder.ApplyConfiguration(new RawListingLarimvConfiguration());
      modelBuilder.ApplyConfiguration(new RawListingQaConfiguration());
      modelBuilder.ApplyConfiguration(new RawListingSilvioXimenesConfiguration());
    }

    public override int SaveChanges()
    {
      UpdateTimestamps();
      return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
      UpdateTimestamps();
      return await base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
      var now = DateTime.UtcNow;

      // Update Larimv listings
      var larimvEntries = ChangeTracker.Entries()
          .Where(e => e.Entity is RawListingLarimv && e.State == EntityState.Modified);

      foreach (var entry in larimvEntries)
      {
        ((RawListingLarimv)entry.Entity).UpdatedAt = now;
      }

      // Update QA listings
      var qaEntries = ChangeTracker.Entries()
          .Where(e => e.Entity is RawListingQa && e.State == EntityState.Modified);

      foreach (var entry in qaEntries)
      {
        ((RawListingQa)entry.Entity).UpdatedAt = now;
      }
    }
  }
}
