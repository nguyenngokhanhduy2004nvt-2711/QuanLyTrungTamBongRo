using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers
{
    public class DangKyHocThuController : Controller
    {
        // NFR-05: mỗi địa chỉ IP chỉ được gửi tối đa 3 lần trong 10 phút (đếm trong bộ nhớ, mất khi khởi động lại ứng dụng)
        private const int ToiDaMoiCuaSo = 3;
        private static readonly TimeSpan CuaSo = TimeSpan.FromMinutes(10);
        private static readonly ConcurrentDictionary<string, Queue<DateTime>> LichSuGui = new();

        private readonly BongRoContext _context;

        public DangKyHocThuController(BongRoContext context)
        {
            _context = context;
        }

        private static bool VuotGioiHan(string ip)
        {
            var bayGio = DateTime.UtcNow;
            var hangDoi = LichSuGui.GetOrAdd(ip, _ => new Queue<DateTime>());
            lock (hangDoi)
            {
                while (hangDoi.Count > 0 && bayGio - hangDoi.Peek() > CuaSo) hangDoi.Dequeue();
                if (hangDoi.Count >= ToiDaMoiCuaSo) return true;
                hangDoi.Enqueue(bayGio);
                return false;
            }
        }

        private IActionResult BaoLoi(string noiDung)
        {
            TempData["LoiDangKy"] = noiDung;
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Gui(DangKyHocThu model)
        {
            var hoTen = (model.HoTen ?? "").Trim();
            var sdt = (model.SoDienThoai ?? "").Trim();

            if (hoTen.Length == 0 || sdt.Length == 0)
                return BaoLoi("Vui lòng nhập họ tên và số điện thoại.");

            if (hoTen.Length < 2 || hoTen.Length > 100 || (model.GhiChu != null && model.GhiChu.Length > 500))
                return BaoLoi("Thông tin nhập vượt quá độ dài cho phép.");

            if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
                return BaoLoi("Số điện thoại gồm 10 chữ số và bắt đầu bằng 0.");

            if (model.NgaySinh.HasValue && model.NgaySinh.Value.Date > DateTime.Today)
                return BaoLoi("Ngày sinh không hợp lệ.");

            if (model.LopHocId.HasValue)
            {
                var lopTonTai = await _context.LopHocs.AnyAsync(x => x.Id == model.LopHocId.Value);
                if (!lopTonTai)
                    return BaoLoi("Lớp học không tồn tại.");
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "khong-ro";
            if (VuotGioiHan(ip))
                return BaoLoi("Bạn đã gửi quá nhiều lần. Vui lòng thử lại sau ít phút.");

            _context.DangKyHocThus.Add(new DangKyHocThu
            {
                HoTen = hoTen,
                SoDienThoai = sdt,
                NgaySinh = model.NgaySinh,
                LopHocId = model.LopHocId,
                GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim(),
                NgayGui = DateTime.Now,
                TrangThai = "Chờ xử lý"
            });
            await _context.SaveChangesAsync();

            TempData["ThongBaoDangKy"] = "Đăng ký học thử thành công! Trung tâm sẽ liên hệ với bạn.";
            return RedirectToAction("Index", "Home");
        }
    }
}