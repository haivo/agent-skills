using Microsoft.EntityFrameworkCore;
using Ordering.Api.Data;
using Ordering.Api.Dtos;

namespace Ordering.Api.Features.Orders.Queries
{
    public record GetOrderById(long Id);

    public class GetOrderByIdHandler(OrderingDbContext db)
        : IQueryHandlers<GetOrderById, OrderResponse?>
    {
        public Task<OrderResponse?> Handle(GetOrderById q, CancellationToken ct) =>
            db.Orders
              .Where(o => o.Id == q.Id)
              .Select(o => new OrderResponse(
                  o.Id,
                  o.CreatedAt,
                  o.Total,
                  o.Items
                   .Select(i => new OrderItemResponse(i.ProductId, i.Quantity, i.UnitPrice))
                   .ToList()))
              .FirstOrDefaultAsync(ct);
    }
}
