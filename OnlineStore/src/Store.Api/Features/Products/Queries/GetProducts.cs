using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;

namespace Store.Api.Features.Products.Queries
{
    public record GetProducts(int page, int pageSize);
    public class GetProductsHandler(StoreDbContext db)
        : IQueryHandlers<GetProducts, List<ProductResponse>>

    {
        public Task<List<ProductResponse>> Handle(GetProducts q, CancellationToken ct) =>
            db.Products
              .OrderBy(p => p.Id).Skip((q.page - 1) * q.pageSize).Take(q.pageSize)
              .Select(p => new ProductResponse(
                    p.Id,
                    p.Name,
                    p.Category,
                    p.Color,
                    p.UnitPrice,
                    p.AvailableQuantity))
              .ToListAsync(ct);
    }
}
