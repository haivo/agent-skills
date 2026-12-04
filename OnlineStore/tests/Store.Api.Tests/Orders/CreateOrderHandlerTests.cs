using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;
using Store.Api.Features.Orders.Commands;
using Store.Api.Middleware;

namespace Store.Api.Tests.Orders
{
    public class CreateOrderHandlerTests
    {
        // Every test gets its own empty in-memory database, so tests never affect each other.
        private static StoreDbContext NewDb() =>
            new(new DbContextOptionsBuilder<StoreDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        private static CreateOrder OrderFor(params OrderItemRequest[] items) =>
            new(new OrderRequest([.. items]));

        [Fact]
        public async Task Reduces_stock_and_calculates_total()
        {
            // Arrange
            using var db = NewDb();
            db.Products.Add(new Product { Id = 1, Name = "Phone", UnitPrice = 100, AvailableQuantity = 5 });
            await db.SaveChangesAsync();
            var handler = new CreateOrderHandler(db);

            // Act
            var result = await handler.Handle(OrderFor(new OrderItemRequest(1, 2)), CancellationToken.None);

            // Assert
            Assert.Equal(200, result.Total);
            Assert.Single(result.Items);
            Assert.Equal(3, (await db.Products.FindAsync(1L))!.AvailableQuantity);
            Assert.Equal(1, await db.Orders.CountAsync());
        }

        [Fact]
        public async Task Merges_duplicate_lines_for_the_same_product()
        {
            using var db = NewDb();
            db.Products.Add(new Product { Id = 1, Name = "Phone", UnitPrice = 100, AvailableQuantity = 5 });
            await db.SaveChangesAsync();
            var handler = new CreateOrderHandler(db);

            var result = await handler.Handle(
                OrderFor(new OrderItemRequest(1, 2), new OrderItemRequest(1, 1)), CancellationToken.None);

            var item = Assert.Single(result.Items);
            Assert.Equal(3, item.Quantity);
            Assert.Equal(300, result.Total);
        }

        [Fact]
        public async Task Throws_conflict_when_stock_is_too_low()
        {
            using var db = NewDb();
            db.Products.Add(new Product { Id = 1, Name = "Phone", UnitPrice = 100, AvailableQuantity = 1 });
            await db.SaveChangesAsync();
            var handler = new CreateOrderHandler(db);

            await Assert.ThrowsAsync<ConflictExceptions>(() =>
                handler.Handle(OrderFor(new OrderItemRequest(1, 2)), CancellationToken.None));

            // Nothing was saved: no order, and the stock is unchanged.
            Assert.Equal(0, await db.Orders.CountAsync());
            Assert.Equal(1, (await db.Products.AsNoTracking().SingleAsync()).AvailableQuantity);
        }

        [Fact]
        public async Task Throws_not_found_for_unknown_product()
        {
            using var db = NewDb();
            var handler = new CreateOrderHandler(db);

            await Assert.ThrowsAsync<NotFoundExceptions>(() =>
                handler.Handle(OrderFor(new OrderItemRequest(999, 1)), CancellationToken.None));
        }
    }
}
