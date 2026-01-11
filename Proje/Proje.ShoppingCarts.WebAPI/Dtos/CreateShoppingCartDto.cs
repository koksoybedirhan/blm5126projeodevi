namespace Proje.ShoppingCarts.WebAPI.Dtos;
public sealed record CreateShoppingCartDto(Guid ProductId,
    int Quantity
);

public sealed record ShoppingCartDto
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal ProductPrice { get; init; }
    public int Quantity { get; init; }
}
