using System.ComponentModel.DataAnnotations;

namespace Ordering.Api.Dtos
{
    public record OrderItemRequest(
    [Range(1, long.MaxValue)] long ProductId,
    [Range(1, 1000)] int Quantity);

    public record OrderRequest(
        [Required, MinLength(1)] List<OrderItemRequest> Items);

    public record OrderItemResponse(long ProductId, int Quantity, decimal UnitPrice);
    public record OrderResponse(long Id, DateTime CreatedAt, decimal Total, List<OrderItemResponse> Items);
}
