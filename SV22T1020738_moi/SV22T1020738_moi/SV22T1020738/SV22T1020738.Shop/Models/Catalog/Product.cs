namespace SV22T1020738.Shop.Models.Catalog;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Unit { get; set; } = "Sản phẩm";
    public string? ImageUrl { get; set; }
    public bool IsSelling { get; set; } = true;
}
