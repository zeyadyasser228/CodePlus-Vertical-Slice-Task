namespace ShopFlow.Features.Cart.AddToCart;

public sealed record AddToCartResponse
{
    public int CartItemId { get; init; }

    public int ProductId { get; init; }

    public int Quantity { get; init; }

    public string Message { get; init; } = string.Empty;
}
