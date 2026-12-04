
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using System.Diagnostics;
using System.Linq;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BongRoContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            BongRoContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Trang chủ
        public IActionResult Index()
        {
            ViewBag.DanhSachLop = _context.LopHocs
                .Where(x => x.TrangThai == TrangThaiLop.DangMo)
                .ToList();

            return View();
        }

        // Trang riêng tư
        public IActionResult Privacy()
        {
            return View();
        }

        // Trang báo lỗi
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
