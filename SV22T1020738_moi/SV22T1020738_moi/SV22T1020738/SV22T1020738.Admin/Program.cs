using SV22T1020738.Admin.AppCodes;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// =======================
// 1. NẠP CẤU HÌNH KẾT NỐI CHO BUSINESS LAYER
// =======================
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")
    ?? "Server=.;Database=LiteCommerceDB;Trusted_Connection=True;TrustServerCertificate=True;";

SV22T1020738.BusinessLayers.Configuration.Initialize(connectionString);
// =======================
// 2. ĐĂNG KÝ CÁC DỊCH VỤ (SERVICES)
// =======================
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews()
    .AddMvcOptions(option =>
    {
        option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    });

// Authentication
builder.Services.AddAuthentication("AdminWebAuth")
    .AddCookie("AdminWebAuth", option =>
    {
        option.Cookie.Name = "SV22T1020738.Admin";
        option.LoginPath = "/Account/Login";
        option.AccessDeniedPath = "/Account/AccessDenied";
        option.ExpireTimeSpan = TimeSpan.FromDays(7);
        option.SlidingExpiration = true;
        option.Cookie.HttpOnly = true;
        option.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(option =>
{
    option.IdleTimeout = TimeSpan.FromHours(2);
    option.Cookie.HttpOnly = true;
    option.Cookie.IsEssential = true;
});

// =======================
// 3. BIÊN DỊCH ỨNG DỤNG (BUILD)
// =======================
var app = builder.Build();

// =======================
// 4. CẤU HÌNH PIPELINE (MIDDLEWARES)
// =======================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Lưu ý: Đặt UseAuthentication trước UseAuthorization
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// Cấu hình Localization (Văn hóa/Ngôn ngữ VN)
var supportedCultures = new[] { new CultureInfo("vi-VN") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("vi-VN"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

// Thiết lập Context cho Application của bạn
ApplicationContext.Configure(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    app.Configuration
);

// =======================
// 5. ĐỊNH TUYẾN & CHẠY ỨNG DỤNG
// =======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();