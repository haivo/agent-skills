using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;

namespace Store.Api.Features.Products.Queries
{
    public record GetProductById(long Id);

    public class GetProductByIdHandler(StoreDbContext db) 
        : IQueryHandlers<GetProductById, ProductResponse?>
    {
        public Task<ProductResponse?> Handle(GetProductById q, CancellationToken ct) =>
            db.Products
              .Where(p => p.Id == q.Id)
              .Select(p => new ProductResponse(
                  p.Id,
                  p.Name,
                  p.Category,
                  p.Color,
                  p.UnitPrice,
                  p.AvailableQuantity))
              .FirstOrDefaultAsync(ct);
    }
}
