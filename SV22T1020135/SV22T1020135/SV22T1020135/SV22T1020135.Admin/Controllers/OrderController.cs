using Microsoft.AspNetCore.Mvc;
using SV22T1020135.BusinessLayers;
using SV22T1020135.Models.Catalog;
using SV22T1020135.Models.Common;
using SV22T1020135.Models.Partner;
using SV22T1020135.Models.Sales;
using System.Security.Claims;
using System.Text.Json;

namespace SV22T1020135.Admin.Controllers
{
    public class OrderController : Controller
    {
        private const string CART_SESSION = "ShoppingCart";
        private const int PAGESIZE = 20;

        // =====================================================
        // CART
        // =====================================================
        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_SESSION);
            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CART_SESSION, JsonSerializer.Serialize(cart));
        }

        public IActionResult ShowCart()
        {
            return PartialView("ShowCart", GetCart());
        }

        [HttpPost]
        public async Task<IActionResult> AddCartItem(int productID, int quantity, decimal salePrice)
        {
            if (quantity <= 0)
                return Json(new { success = false, message = "Số lượng phải > 0" });

            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
                return Json(new { success = false, message = "Không tìm thấy sản phẩm" });

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductID = productID,
                    ProductName = product.ProductName,
                    Quantity = quantity,
                    SalePrice = salePrice,
                    Photo = product.Photo,
                    Unit = product.Unit
                });
            }
            else
            {
                item.Quantity += quantity;
                item.SalePrice = salePrice;
            }

            SaveCart(cart);
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult UpdateCartItem(int productId, int quantity, decimal salePrice)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);

            if (item == null)
                return Json(new { success = false });

            if (quantity <= 0)
                cart.Remove(item);
            else
            {
                item.Quantity = quantity;
                item.SalePrice = salePrice;
            }

            SaveCart(cart);
            return Json(new { success = true });
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == id);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Create");
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CART_SESSION);
            return Json(new { success = true });
        }

        // =====================================================
        // CREATE ORDER
        // =====================================================
        public async Task<IActionResult> Create()
        {
            var input = new PaginationSearchInput { Page = 1, PageSize = 1000 };

            var customers = await PartnerDataService.ListCustomersAsync(input);
            ViewBag.Customers = customers?.DataItems ?? new List<Customer>();

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            return View(GetCart());
        }

        public async Task<IActionResult> SearchProduct(int page = 1, string searchValue = "")
        {
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = PAGESIZE,
                SearchValue = searchValue
            };

            var data = await CatalogDataService.ListProductsAsync(input);
            return PartialView("SearchProduct", data);
        }

        // =====================================================
        // SAVE ORDER (FIX CHUẨN)
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Init(int customerID, string deliveryProvince, string deliveryAddress)
        {
            try
            {
                var cart = GetCart();

                if (!cart.Any())
                    return Json(new { success = false, message = "Giỏ hàng trống" });

                if (customerID <= 0 || string.IsNullOrWhiteSpace(deliveryAddress))
                    return Json(new { success = false, message = "Thiếu thông tin" });

                int employeeId = 1;
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(claim))
                    int.TryParse(claim, out employeeId);

                var order = new Order
                {
                    CustomerID = customerID,
                    OrderTime = DateTime.Now,
                    DeliveryProvince = deliveryProvince ?? "",
                    DeliveryAddress = deliveryAddress,
                    EmployeeID = employeeId,
                    Status = OrderStatusEnum.New
                };

                var details = cart.Select(x => new OrderDetail
                {
                    ProductID = x.ProductID,
                    Quantity = x.Quantity,
                    SalePrice = x.SalePrice
                }).ToList();

                int orderId = await SalesDataService.SaveOrderAsync(order, details);

                if (orderId > 0)
                {
                    HttpContext.Session.Remove(CART_SESSION);

                    // 🔥 FIX: redirect luôn
                    return Json(new
                    {
                        success = true,
                        redirect = Url.Action("Detail", new { id = orderId })
                    });
                }

                return Json(new { success = false, message = "Lưu DB thất bại" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // =====================================================
        // DETAIL (FIX 404)
        // =====================================================
        public async Task<IActionResult> Detail(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);

            if (order == null)
                return NotFound();

            var details = await SalesDataService.ListOrderDetailsAsync(id);

            ViewBag.OrderDetails = details;

            return View(order);
        }

        // =====================================================
        // INDEX (OPTIONAL - DANH SÁCH ĐƠN)
        // =====================================================
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = PAGESIZE,
                SearchValue = searchValue
            };

            var data = await SalesDataService.ListOrdersAsync(input);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> Shipping(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
                return NotFound();

            ViewBag.OrderID = id;

            // Lấy danh sách Shipper từ PartnerDataService
            var input = new PaginationSearchInput { Page = 1, PageSize = 1000, SearchValue = "" };
            var result = await PartnerDataService.ListShippersAsync(input);
            ViewBag.Shippers = result.DataItems;

            return PartialView("Shipping");
        }

        [HttpPost]
        public async Task<IActionResult> Shipping(int id, int shipperID)
        {
            try
            {
                if (shipperID <= 0)
                    return Json(new { success = false, message = "Vui lòng chọn người giao hàng" });

                var order = await SalesDataService.GetOrderAsync(id);
                if (order == null)
                    return Json(new { success = false, message = "Đơn hàng không tồn tại" });

                // GÁN DỮ LIỆU (ÉP KIỂU CHUẨN)
                order.ShipperID = shipperID;
                order.Status = OrderStatusEnum.Shipping; // Sử dụng tên Enum thay vì số nguyên
                order.ShippedTime = DateTime.Now;

                bool result = await SalesDataService.UpdateOrderAsync(order);
                if (result)
                {
                    return Json(new { success = true, redirect = Url.Action("Detail", new { id = id }) });
                }
                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Search(int page = 1, string searchValue = "", int status = 0)
        {
            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = PAGESIZE,
                SearchValue = searchValue,
                Status = (OrderStatusEnum)status
            };

            var data = await SalesDataService.ListOrdersAsync(input);

            return PartialView("Search", data);
        }
        // =====================================================
        // ACCEPT ORDER
        // =====================================================
        public async Task<IActionResult> Accept(int id)
        {
            bool result = await SalesDataService.AcceptOrderAsync(id);

            if (!result)
                return Content("Không thể duyệt đơn hàng");

            return RedirectToAction("Detail", new { id = id });
        }

        // =====================================================
        // REJECT ORDER
        // =====================================================

        // =====================================================
        // CANCEL ORDER
        // =====================================================
        public async Task<IActionResult> Cancel(int id)
        {
            bool result = await SalesDataService.CancelOrderAsync(id);

            if (!result)
                return Content("Không thể hủy đơn hàng");

            return RedirectToAction("Detail", new { id = id });
        }
        // =====================================================
        // DELETE ORDER (HÀM CÒN THIẾU)
        // =====================================================
        public async Task<IActionResult> Delete(int id)
        {
            // Gọi layer nghiệp vụ để thực hiện xóa
            // Lưu ý: Đảm bảo trong SalesDataService đã có hàm DeleteOrderAsync
            bool result = await SalesDataService.DeleteOrderAsync(id);

            if (!result)
            {
                // Nếu không xóa được (có thể do ràng buộc dữ liệu hoặc logic nghiệp vụ)
                // Bạn có thể dùng TempData để báo lỗi về trang Detail
                TempData["ErrorMessage"] = "Không thể xóa đơn hàng này (đơn hàng đã có dữ liệu liên quan hoặc trạng thái không cho phép xóa).";
                return RedirectToAction("Detail", new { id = id });
            }

            // Xóa thành công thì quay về danh sách đơn hàng
            return RedirectToAction("Index");
        }
        // =====================================================
        // REJECT ORDER
        // =====================================================
        public async Task<IActionResult> Reject(int id)
        {
            bool result = await SalesDataService.RejectOrderAsync(id);
            if (!result)
                return Content("Không thể từ chối đơn hàng này.");

            return RedirectToAction("Detail", new { id = id });
        }
        // =====================================================
        // FINISH ORDER
        // =====================================================
        public async Task<IActionResult> Finish(int id)
        {
            bool result = await SalesDataService.FinishOrderAsync(id);
            if (!result)
                return Content("Không thể hoàn tất đơn hàng này.");

            return RedirectToAction("Detail", new { id = id });
        }
    }
}