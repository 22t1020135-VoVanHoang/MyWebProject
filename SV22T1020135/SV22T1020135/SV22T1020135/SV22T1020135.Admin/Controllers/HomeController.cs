using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SV22T1020135.Admin.Models;

namespace SV22T1020135.Admin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        /// <summary>
        /// Hm kh?i t?o c?a HomeController, t? ??ng tim (Dependency Injection) d?ch v? logging.
        /// </summary>
        /// <param name="logger">D?ch v? ghi log c?a h? th?ng ?? theo di ho?t ??ng v l?i.</param>
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Hi?n th? trang ch? (Dashboard) c?a h? th?ng qu?n tr? vin.
        /// N?i th??ng ch?a cc bi?u ?? th?ng k, thng tin t?ng quan.
        /// </summary>
        /// <returns>Tr? v? View trang ch? (Index).</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Hi?n th? trang thng tin v? chnh sch b?o m?t (Privacy Policy) c?a h? th?ng.
        /// </summary>
        /// <returns>Tr? v? View ch?a n?i dung chnh sch b?o m?t.</returns>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Hi?n th? trang thng bo l?i chung c?a h? th?ng khi c Exception (ngo?i l?) khng mong mu?n x?y ra.
        /// </summary>
        /// <returns>Tr? v? View "Error" km theo m ??nh danh c?a request (RequestId) ?? l?p trnh vin d? dng tra c?u (debug) l?i.</returns>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}