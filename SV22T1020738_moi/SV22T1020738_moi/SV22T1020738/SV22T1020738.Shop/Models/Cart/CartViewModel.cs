namespace SV22T1020738.Shop.Models.Cart;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(x => x.Total);
}