using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;
using Store.Api.Features.Products.Commands;
using Store.Api.Features.Products.Queries;
using Store.Api.Middleware;

namespace Store.Api.Tests.Products
{
    public class ProductHandlerTests
    {
        // Every test gets its own empty in-memory database, so tests never affect each other.
        private static StoreDbContext NewDb() =>
            new(new DbContextOptionsBuilder<StoreDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        // The only place that builds a ProductRequest. If the DTO changes, change it here.
        private static ProductRequest Request(
            string name = "Phone", decimal unitPrice = 100, int availableQuantity = 5) =>
            new(0, name, "Electronics", "Black", unitPrice, availableQuantity);

        private static async Task SeedAsync(StoreDbContext db, int count)
        {
            for (var id = 1; id <= count; id++)
                db.Products.Add(new Product { Id = id, Name = $"Product {id}", UnitPrice = id * 10, AvailableQuantity = id });
            await db.SaveChangesAsync();
        }

        // ---------- Create ----------

        [Fact]
        public async Task Create_saves_the_product_and_returns_it_with_an_id()
        {
            using var db = NewDb();
            var handler = new CreateProductHandler(db);

            var result = await handler.Handle(new CreateProduct(Request("Tablet", 250, 7)), CancellationToken.None);

            Assert.True(result.Id > 0);
            Assert.Equal("Tablet", result.Name);
            Assert.Equal(250, result.UnitPrice);
            Assert.Equal(7, result.AvailableQuantity);

            var saved = await db.Products.SingleAsync();
            Assert.Equal(result.Id, saved.Id);
            Assert.Equal("Tablet", saved.Name);
        }

        // ---------- Update ----------

        [Fact]
        public async Task Update_changes_every_field_of_the_product()
        {
            using var db = NewDb();
            await SeedAsync(db, 1);
            var handler = new UpdateProductHandler(db);

            await handler.Handle(new UpdateProduct(1, Request("Renamed", 999, 42)), CancellationToken.None);

            var saved = await db.Products.AsNoTracking().SingleAsync();
            Assert.Equal("Renamed", saved.Name);
            Assert.Equal("Electronics", saved.Category);
            Assert.Equal("Black", saved.Color);
            Assert.Equal(999, saved.UnitPrice);
            Assert.Equal(42, saved.AvailableQuantity);
        }

        [Fact]
        public async Task Update_throws_not_found_for_unknown_product()
        {
            using var db = NewDb();
            var handler = new UpdateProductHandler(db);

            await Assert.ThrowsAsync<NotFoundExceptions>(() =>
                handler.Handle(new UpdateProduct(999, Request()), CancellationToken.None));
        }

        // ---------- Delete ----------

        [Fact]
        public async Task Delete_removes_only_the_requested_product()
        {
            using var db = NewDb();
            await SeedAsync(db, 2);
            var handler = new DeleteProductHandler(db);

            await handler.Handle(new DeleteProduct(1), CancellationToken.None);

            var remaining = await db.Products.SingleAsync();
            Assert.Equal(2, remaining.Id);
        }

        [Fact]
        public async Task Delete_throws_not_found_for_unknown_product()
        {
            using var db = NewDb();
            var handler = new DeleteProductHandler(db);

            await Assert.ThrowsAsync<NotFoundExceptions>(() =>
                handler.Handle(new DeleteProduct(999), CancellationToken.None));
        }

        // ---------- GetProductById ----------

        [Fact]
        public async Task GetById_returns_the_product()
        {
            using var db = NewDb();
            await SeedAsync(db, 3);
            var handler = new GetProductByIdHandler(db);

            var result = await handler.Handle(new GetProductById(2), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
            Assert.Equal("Product 2", result.Name);
            Assert.Equal(20, result.UnitPrice);
        }

        [Fact]
        public async Task GetById_returns_null_for_unknown_product()
        {
            using var db = NewDb();
            var handler = new GetProductByIdHandler(db);

            var result = await handler.Handle(new GetProductById(999), CancellationToken.None);

            Assert.Null(result);
        }

        // ---------- GetProducts (paging) ----------

        [Fact]
        public async Task GetProducts_returns_the_first_page_ordered_by_id()
        {
            using var db = NewDb();
            await SeedAsync(db, 5);
            var handler = new GetProductsHandler(db);

            var result = await handler.Handle(new GetProducts(1, 2), CancellationToken.None);

            Assert.Equal([1L, 2L], result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetProducts_skips_earlier_pages()
        {
            using var db = NewDb();
            await SeedAsync(db, 5);
            var handler = new GetProductsHandler(db);

            var result = await handler.Handle(new GetProducts(2, 2), CancellationToken.None);

            Assert.Equal([3L, 4L], result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetProducts_returns_a_short_last_page_and_then_nothing()
        {
            using var db = NewDb();
            await SeedAsync(db, 5);
            var handler = new GetProductsHandler(db);

            var lastPage = await handler.Handle(new GetProducts(3, 2), CancellationToken.None);
            var pastTheEnd = await handler.Handle(new GetProducts(4, 2), CancellationToken.None);

            Assert.Single(lastPage);
            Assert.Empty(pastTheEnd);
        }
    }
}
