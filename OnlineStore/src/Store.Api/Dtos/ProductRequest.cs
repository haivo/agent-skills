namespace Store.Api.Dtos
{
    public record ProductRequest(
        long Id,
        string Name,
        string? Category,
        string? Color,
        decimal UnitPrice,
        int AvailableQuantity);
}
