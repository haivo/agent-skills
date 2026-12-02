using System.ComponentModel.DataAnnotations;

namespace Store.Api.Dtos
{
    public record ProductRequest(
        long Id,
        [Required, StringLength(100)]string Name,
        [StringLength(100)]string? Category,
        [StringLength(20)]string? Color,
        [Range(0, 9999999)]decimal UnitPrice,
        [Range(1, int.MaxValue)]int AvailableQuantity);
}
