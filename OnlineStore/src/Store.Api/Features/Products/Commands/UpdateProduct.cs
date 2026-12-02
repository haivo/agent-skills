using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;

namespace Store.Api.Features.Products.Commands
{
    public record UpdateProduct(long Id, ProductRequest request);
    public class UpdateProductHandler(StoreDbContext db)
        : ICommandHandlers<UpdateProduct, bool>
    {
        public async Task<bool> Handle(UpdateProduct c, CancellationToken ct)
        {
            var product = await db.Products.FindAsync([c.Id], ct);

            if (product is null) return false;

            var r = c.request;
            product.Name = r.Name;
            product.Category = r.Category;
            product.Color = r.Color;
            product.UnitPrice = r.UnitPrice;
            product.AvailableQuantity = r.AvailableQuantity;

            await db.SaveChangesAsync(ct);
            return true;

        }
    }
}
