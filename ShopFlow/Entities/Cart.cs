using System.Collections.Generic;

namespace ShopFlow.Entities;

public class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
