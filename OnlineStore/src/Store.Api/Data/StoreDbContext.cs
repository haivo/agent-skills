using Microsoft.EntityFrameworkCore;
using Store.Api.Entities;

namespace Store.Api.Data
{
    public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Product>(e =>
            {
                e.Property(p => p.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
                e.Property(p => p.Category).HasMaxLength(100).IsUnicode(false);
                e.Property(p => p.Color).HasMaxLength(20).IsUnicode(false);
                e.Property(p => p.UnitPrice).HasPrecision(18, 2);
            });

            b.Entity<Order>(e => e.Property(o => o.Total).HasPrecision(18, 2));
            b.Entity<OrderItem>(e => e.Property(oi => oi.UnitPrice).HasPrecision(18, 2));
        }
    }
}
