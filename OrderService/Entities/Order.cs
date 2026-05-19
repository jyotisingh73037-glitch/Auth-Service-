namespace OrderService.Entities
{
    public class Order
    {
        public Guid OrderId { get; set; }

        public Guid UserId { get; set; }

        public string OrderStatus { get; set; } = "CREATED";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
