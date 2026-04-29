using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020135.BusinessLayers;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SV22T1020135.Admin.Controllers
{
    [Authorize] // Bảo vệ toàn bộ Controller, ai chưa đăng nhập sẽ bị đẩy ra ngoài
    public class AccountController : Controller
    {
        [HttpGet]
        [AllowAnonymous] // Riêng trang Đăng nhập thì ai cũng vào được
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Giữ lại email người dùng vừa nhập lên ô input
            ViewBag.Email = email;

            // 1. Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ Email và Mật khẩu!");
                return View();
            }

            // 2. Gọi CSDL kiểm tra tài khoản
            var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(email, password);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại! Tài khoản hoặc mật khẩu không chính xác.");
                return View();
            }

            // 3. Đăng nhập thành công -> Tạo phiên đăng nhập (Cookie)
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, userAccount.UserName), // Lưu UserName gốc để dùng khi đổi mật khẩu
                new Claim(ClaimTypes.Name, userAccount.DisplayName ?? userAccount.UserName),
                new Claim(ClaimTypes.Email, userAccount.Email ?? email),
                new Claim("Photo", string.IsNullOrEmpty(userAccount.Photo) ? "nophoto.png" : userAccount.Photo),
                new Claim(ClaimTypes.Role, userAccount.RoleNames ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Khớp hoàn toàn với tên bạn đặt trong Program.cs
            await HttpContext.SignInAsync("AdminWebAuth", principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminWebAuth");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            // 1. Kiểm tra dữ liệu đầu vào rỗng
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            // 2. Kiểm tra xác nhận mật khẩu
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không trùng khớp.";
                return View();
            }

            // 3. Lấy UserName của tài khoản đang đăng nhập (Đã sửa lỗi cảnh báo Null)
            string userName = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            if (string.IsNullOrEmpty(userName))
            {
                // Nếu bị mất Session/Cookie thì đẩy ra trang Đăng nhập
                return RedirectToAction("Login");
            }

            // 4. Kiểm tra mật khẩu cũ có đúng không
            var checkOldPassword = await SecurityDataService.AuthorizeEmployeeAsync(userName, oldPassword);
            if (checkOldPassword == null)
            {
                ViewBag.Error = "Mật khẩu cũ không chính xác.";
                return View();
            }

            // 5. Cập nhật mật khẩu mới
            bool result = await SecurityDataService.ChangeEmployeePasswordAsync(userName, newPassword);
            if (result)
            {
                ViewBag.Success = "Đổi mật khẩu thành công!";
            }
            else
            {
                ViewBag.Error = "Lỗi hệ thống. Đổi mật khẩu thất bại!";
            }

            return View();
        }
    }
}