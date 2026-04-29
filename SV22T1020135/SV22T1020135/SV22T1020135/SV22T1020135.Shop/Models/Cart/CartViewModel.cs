namespace SV22T1020135.Shop.Models.Cart;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(x => x.Total);
}