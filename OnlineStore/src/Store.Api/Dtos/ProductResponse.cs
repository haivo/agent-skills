namespace Store.Api.Dtos
{
    public record ProductResponse(
        long Id,
        string? Name,
        string? Category,
        string? Color,
        decimal UnitPrice,
        int AvailableQuantity);
}
