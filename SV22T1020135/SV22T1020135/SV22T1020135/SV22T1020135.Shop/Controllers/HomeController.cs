using Microsoft.AspNetCore.Mvc;
using SV22T1020135.Shop.Services;

namespace SV22T1020135.Shop.Controllers;

public class HomeController : Controller
{
    private readonly StoreService _storeService;

    public HomeController(StoreService storeService)
    {
        _storeService = storeService;
    }

    public IActionResult Index()
    {
        var products = _storeService
            .GetProducts()
            .Take(21)
            .ToList();

        return View(products);
    }
}
