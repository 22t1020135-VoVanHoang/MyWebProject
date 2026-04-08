namespace SV22T1020738.Shop.Models.Catalog;

public class ProductFilterModel
{
    public int CategoryId { get; set; }
    public string Keyword { get; set; } = string.Empty;
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
