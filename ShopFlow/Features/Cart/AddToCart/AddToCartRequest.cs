using System.ComponentModel.DataAnnotations;

namespace ShopFlow.Features.Cart.AddToCart;

public sealed record AddToCartRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0.")]
    public int ProductId { get; init; }

    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; init; }
}
