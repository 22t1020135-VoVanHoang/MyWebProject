using Microsoft.AspNetCore.Mvc;
using SV22T1020135.Shop.Models.Catalog;
using SV22T1020135.Shop.Services;

namespace SV22T1020135.Shop.Controllers;

public class CatalogController : Controller
{
    private readonly StoreService _storeService;

    public CatalogController(StoreService storeService)
    {
        _storeService = storeService;
    }

    public IActionResult Index([FromQuery] ProductFilterModel filter)
    {
        var model = new ProductListViewModel
        {
            Filter = filter,
            Categories = _storeService.GetCategories(),
            Products = _storeService.GetProducts(filter)
        };
        return View(model);
    }

    public IActionResult Details(int id)
    {
        var product = _storeService.GetProduct(id);
        if (product == null)
            return NotFound();

        ViewBag.CategoryName = _storeService.GetCategories().FirstOrDefault(x => x.Id == product.CategoryId)?.Name ?? "Khác";
        return View(product);
    }
}
