using Microsoft.EntityFrameworkCore;
using Store.Api.Entities;

namespace Store.Api.Data
{
    public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Product>(e =>
            {
                e.Property(p => p.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
                e.Property(p => p.Category).HasMaxLength(100).IsUnicode(false);
                e.Property(p => p.Color).HasMaxLength(20).IsUnicode(false);
                e.Property(p => p.UnitPrice).HasPrecision(18, 2);
            });
        }
    }
}
