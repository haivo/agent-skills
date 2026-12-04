using Ordering.Api.Clients;
using Ordering.Api.Data;
using Ordering.Api.Dtos;
using Ordering.Api.Entities;
using Ordering.Api.Middleware;

namespace Ordering.Api.Features.Orders.Commands
{
    public record CreateOrder(OrderRequest request);
    public class CreateOrderHandler(OrderingDbContext db, CatalogClient catalog)
        : ICommandHandlers<CreateOrder, OrderResponse>
    {
        public async Task<OrderResponse> Handle(CreateOrder c, CancellationToken ct)
        {
            var lines = c.request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) })
                .ToList();

            var order = new Order { CreatedAt = DateTime.UtcNow };

            foreach (var line in lines)
            {
                // Ask the catalog service (Store.Api) for the product over HTTP.
                var product = await catalog.GetProduct(line.ProductId, ct);

                if (product is null)
                    throw new NotFoundExceptions($"Product {line.ProductId} was not found.");

                if (product.AvailableQuantity < line.Quantity)
                    throw new ConflictExceptions($"Not enough stock for product {product.Id}.");

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = line.Quantity,
                    UnitPrice = product.UnitPrice
                });
            }

            order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
            db.Orders.Add(order);
            await db.SaveChangesAsync(ct);

            return new OrderResponse(order.Id, order.CreatedAt, order.Total,
                order.Items.Select(i => new OrderItemResponse(i.ProductId, i.Quantity, i.UnitPrice)).ToList());
        }
    }
}
