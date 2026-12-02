using Store.Api.Data;
using Store.Api.Middleware;

namespace Store.Api.Features.Products.Commands
{
    public record DeleteProduct(long Id);
    public class DeleteProductHandler(StoreDbContext db)
        : ICommandHandlers<DeleteProduct, bool>
    {
        public async Task<bool> Handle(DeleteProduct c, CancellationToken ct)
        {
            var product = await db.Products.FindAsync([c.Id], ct);
            if (product is null)
                throw new NotFoundExceptions($"Product {c.Id} was not found.");

            db.Products.Remove(product);
            await db.SaveChangesAsync(ct);
            return true;
        }
    }
}
