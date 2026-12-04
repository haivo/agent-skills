using Microsoft.EntityFrameworkCore;
using Ordering.Api.Entities;

namespace Ordering.Api.Data
{
    public class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
    {
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Order>(e => e.Property(o => o.Total).HasPrecision(18, 2));
            b.Entity<OrderItem>(e => e.Property(oi => oi.UnitPrice).HasPrecision(18, 2));
        }
    }
}
