using Microsoft.AspNetCore.Http.Connections;
using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;

namespace Store.Api.Features.Products.Commands
{
    public record CreateProduct(ProductRequest request);
    public class CreateProductHandler(StoreDbContext db)
        : ICommandHandlers<CreateProduct, ProductResponse>
    {
        public async Task<ProductResponse> Handle(CreateProduct c, CancellationToken ct)
        {
            var r = c.request;
            var product = new Product
            {
                Name = r.Name,
                Category = r.Category,
                Color = r.Color,
                UnitPrice = r.UnitPrice,
                AvailableQuantity = r.AvailableQuantity
            };

            db.Products.Add(product);
            await db.SaveChangesAsync(ct);
            return new ProductResponse(
                product.Id,
                product.Name,
                product.Category,
                product.Color,
                product.UnitPrice,
                product.AvailableQuantity
                );
        }
    }
}
