using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SV22T1020738.Shop.Models.Account;
using SV22T1020738.Shop.Services;
using System.Security.Claims;

namespace SV22T1020738.Shop.Controllers;

public class AccountController : Controller
{
    private readonly StoreService _storeService;
    private const string SessionUserId = "Shop.CurrentUserId";

    public AccountController(StoreService storeService)
    {
        _storeService = storeService;
    }

    public IActionResult Register() => View(new RegisterModel());

    [HttpPost]
    public IActionResult Register(RegisterModel model)
    {
        if (_storeService.UserNameExists(model.UserName))
            ModelState.AddModelError(nameof(model.UserName), "Tên đăng nhập đã tồn tại");

        if (_storeService.EmailExists(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng");

        if (!ModelState.IsValid)
            return View(model);

        _storeService.Register(model);

        TempData["Message"] = "Đăng ký tài khoản thành công. Vui lòng đăng nhập.";
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var account = _storeService.Login(model.UserName, model.Password);
        if (account == null)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
            return View(model);
        }

        HttpContext.Session.SetInt32(SessionUserId, account.Id);
        await SignInUserAsync(account);

        TempData["Message"] = $"Xin chào {account.UserName}";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Remove(SessionUserId);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        TempData["Message"] = "Bạn đã đăng xuất";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Profile()
    {
        var account = GetCurrentAccount();
        if (account == null)
            return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(Profile)) });

        var model = new ProfileModel
        {
            Id = account.Id,
            FullName = account.FullName,
            Email = account.Email,
            Phone = account.Phone,
            Address = account.Address
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Profile(ProfileModel model)
    {
        var account = GetCurrentAccount();
        if (account == null)
            return RedirectToAction(nameof(Login));

        model.Id = account.Id;

        if (_storeService.EmailExists(model.Email, model.Id))
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng");

        if (!ModelState.IsValid)
            return View(model);

        _storeService.UpdateProfile(model);
        TempData["Message"] = "Cập nhật thông tin cá nhân thành công";
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult ChangePassword()
    {
        if (GetCurrentAccount() == null)
            return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(ChangePassword)) });

        return View(new ChangePasswordModel());
    }

    [HttpPost]
    public IActionResult ChangePassword(ChangePasswordModel model)
    {
        var account = GetCurrentAccount();
        if (account == null)
            return RedirectToAction(nameof(Login));

        if (!ModelState.IsValid)
            return View(model);

        if (!_storeService.ChangePassword(account.Id, model.OldPassword, model.NewPassword))
        {
            ModelState.AddModelError(nameof(model.OldPassword), "Mật khẩu cũ không đúng");
            return View(model);
        }

        TempData["Message"] = "Đổi mật khẩu thành công";
        return RedirectToAction(nameof(Profile));
    }

    private CustomerAccount? GetCurrentAccount()
    {
        var userId = HttpContext.Session.GetInt32(SessionUserId);
        return userId.HasValue ? _storeService.GetAccount(userId.Value) : null;
    }

    private async Task SignInUserAsync(CustomerAccount account)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, account.UserName)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );
    }
}