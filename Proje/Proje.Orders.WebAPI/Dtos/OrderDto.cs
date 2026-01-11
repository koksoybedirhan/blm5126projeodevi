namespace Proje.Orders.WebAPI.Dtos
{
    public sealed record OrderDto
    {
        public Guid Id { get; init; }
        public Guid ProductId { get; init; }
        public string ProductName { get; init; } = default!;
        public int Quantity { get; init; }
        public decimal Price { get; init; }
        public DateTime CreatAt { get; init; }
    }
}
