using FeatureFlag.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlag.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Feature> Features => Set<Feature>();
        public DbSet<FeatureOverride> Overrides => Set<FeatureOverride>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Feature>()
                .HasIndex(f => f.Key)
                .IsUnique();
        }
    }
}
