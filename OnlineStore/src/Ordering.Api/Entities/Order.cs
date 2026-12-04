namespace Ordering.Api.Entities
{
    public class Order
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }
        public List<OrderItem> Items { get; set; } = [];
    }
}
