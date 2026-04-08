namespace SV22T1020738.Shop.Models.Catalog;

public class ProductListViewModel
{
    public ProductFilterModel Filter { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}
