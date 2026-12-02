using Store.Api.Data;

namespace Store.Api.Features.Products.Commands
{
    public record DeleteProduct(long Id);
    public class DeleteProductHandler(StoreDbContext db)
        : ICommandHandlers<DeleteProduct, bool>
    {
        public async Task<bool> Handle(DeleteProduct c, CancellationToken ct)
        {
            var product = await db.Products.FindAsync([c.Id], ct);
            if (product is null) return false;

            db.Products.Remove(product);
            await db.SaveChangesAsync(ct);
            return true;
        }
    }
}
