using Microsoft.AspNetCore.Mvc;
using SV22T1020135.Shop.Models.Cart;
using SV22T1020135.Shop.Services;

namespace SV22T1020135.Shop.Controllers;

public class CartController : Controller
{
    private readonly StoreService _storeService;
    private const string SessionUserId = "Shop.CurrentUserId";

    public CartController(StoreService storeService)
    {
        _storeService = storeService;
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);

        var model = new CartViewModel
        {
            Items = new List<CartItem>()
        };

        if (userId.HasValue)
        {
            model.Items = _storeService.GetCart(userId.Value);
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1)
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
        {
            TempData["Message"] = "Bạn cần đăng nhập trước khi thêm sản phẩm vào giỏ hàng.";
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Catalog") });
        }

        var product = _storeService.GetProduct(productId);
        if (product == null)
        {
            TempData["Message"] = "Sản phẩm không tồn tại.";
            return RedirectToAction("Index", "Catalog");
        }

        _storeService.AddToCart(userId.Value, productId, quantity);

        TempData["Message"] = "Đã thêm sản phẩm vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });

        _storeService.UpdateCartItem(userId.Value, productId, quantity);

        TempData["Message"] = "Đã cập nhật giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });

        _storeService.RemoveFromCart(userId.Value, productId);

        TempData["Message"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }
}