using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;
using Store.Api.Middleware;
using Microsoft.EntityFrameworkCore;

namespace Store.Api.Features.Orders.Commands
{
    public record CreateOrder(OrderRequest request);
    public class CreateOrderHandler(StoreDbContext db)
        : ICommandHandlers<CreateOrder, OrderResponse>
    {
        public async Task<OrderResponse> Handle(CreateOrder c, CancellationToken ct)
        {
            var lines = c.request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) })
                .ToList();

            var ids = lines.Select(l => l.ProductId).ToList();
            var products = await db.Products
                .Where(p => ids.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, ct);

            var order = new Order { CreatedAt = DateTime.UtcNow };

            foreach (var line in lines)
            {
                if (!products.TryGetValue(line.ProductId, out var product))
                    throw new NotFoundExceptions($"Product {line.ProductId} was not found.");

                if (product.AvailableQuantity < line.Quantity)
                    throw new ConflictExceptions($"Not enough stock for product {product.Id}.");

                product.AvailableQuantity -= line.Quantity;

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
