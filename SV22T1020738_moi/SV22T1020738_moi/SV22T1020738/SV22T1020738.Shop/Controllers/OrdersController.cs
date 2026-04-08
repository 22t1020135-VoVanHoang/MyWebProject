using Microsoft.AspNetCore.Mvc;
using SV22T1020738.Shop.Services;

namespace SV22T1020738.Shop.Controllers;

public class OrdersController : Controller
{
    private readonly StoreService _storeService;
    private const string SessionUserId = "Shop.CurrentUserId";

    public OrdersController(StoreService storeService)
    {
        _storeService = storeService;
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });

        var orders = _storeService.GetOrdersByCustomer(userId.Value);
        return View(orders);
    }

    public IActionResult Details(int id)
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Details), new { id }) });

        var order = _storeService.GetOrder(id, userId.Value);
        if (order == null)
            return NotFound();

        ViewBag.StatusText = StoreService.GetStatusText(order.Status);
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(SV22T1020738.Shop.Models.Order.OrderCheckoutModel model)
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });

        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Vui lòng nhập đầy đủ thông tin đặt hàng.";
            return RedirectToAction("Index", "Cart");
        }

        var success = _storeService.PlaceOrder(
            userId.Value,
            model.ReceiverName,
            model.Phone,
            model.Province,
            model.Address,
            model.Note ?? ""
        );

        if (!success)
        {
            TempData["Message"] = "Không thể đặt hàng. Giỏ hàng của bạn có thể đang trống.";
            return RedirectToAction("Index", "Cart");
        }

        TempData["Message"] = "Đặt hàng thành công.";
        return RedirectToAction(nameof(Index));
    }
}