using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers
{
    [VaiTro(VaiTros.Admin)]
    public class AdminController : Controller
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private readonly BongRoContext _db;

        public AdminController(BongRoContext db)
        {
            _db = db;
        }

        private string LayTenAdmin()
        {
            return HttpContext.Session.GetString("HoTen")
                ?? User.Identity?.Name
                ?? "Quản trị viên";
        }

        private int? LayNguoiDungIdHienTai()
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out var parsedId))
                return parsedId;
            return HttpContext.Session.GetInt32("UserId");
        }

        public async Task<IActionResult> Index(string? q)
        {
            var homNay = DateTime.Today;
            var thuText = homNay.ToString("dddd, dd/MM/yyyy", Vi).ToUpper(Vi);

            var vm = new AdminDashboardVM
            {
                TenAdmin = LayTenAdmin(),
                NgayHienTaiText = thuText,
                TongHocVien = await _db.HocViens.CountAsync(),
                TongHlv = await _db.HuanLuyenViens.CountAsync(),
                SoLopDangMo = await _db.LopHocs.CountAsync(l => l.TrangThai == TrangThaiLop.DangMo),
                SoSanTap = await _db.Sans.CountAsync(s => s.DangMo),
                ChoDuyetDangKy = await _db.DangKyLops.CountAsync(d => d.TrangThai == TrangThaiDangKy.ChoDuyet),
                ChoXacNhanHoaDon = await _db.HoaDons.CountAsync(h => h.TrangThai == TrangThaiHoaDon.ChoXacNhan),
                GopYChuaDoc = await _db.GopYs.CountAsync(g => g.TrangThai == TrangThaiGopY.ChuaDoc)
            };

            var soLuongThangNay = await _db.BangLuongs
                .CountAsync(b => b.Thang == homNay.Month && b.Nam == homNay.Year);
            vm.BangLuongThangChuaNhap = soLuongThangNay == 0 && vm.TongHlv > 0 ? 1 : 0;

            var hoaDonDaTra = await _db.HoaDons
                .Where(h => h.TrangThai == TrangThaiHoaDon.DaThanhToan)
                .ToListAsync();

            var thangList = new List<(DateTime Moc, decimal Tien, bool HienTai)>();
            for (int i = 5; i >= 0; i--)
            {
                var moc = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-i);
                var tongTien = hoaDonDaTra
                    .Where(h =>
                    {
                        var ngay = h.NgayDong ?? DateTime.MinValue;
                        return ngay.Year == moc.Year && ngay.Month == moc.Month;
                    })
                    .Sum(h => h.SoTien);
                thangList.Add((moc, tongTien, i == 0));
            }

            var maxTien = thangList.Max(x => x.Tien);
            vm.DoanhThu6Thang = thangList.Select(x => new DoanhThuThangVM
            {
                NhanThang = $"T{x.Moc.Month}",
                DoanhThu = x.Tien,
                PhanTramChieuCao = maxTien > 0
                    ? Math.Max(8, (int)Math.Round((double)(x.Tien / maxTien) * 90))
                    : (x.HienTai ? 35 : 15),
                LaThangHienTai = x.HienTai
            }).ToList();

            var hoatDong = new List<HoatDongGanDayVM>();

            var dkMoi = await _db.DangKyLops
                .Include(d => d.HocVien)
                .Include(d => d.LopHoc)
                .OrderByDescending(d => d.NgayGui)
                .Take(2)
                .ToListAsync();
            foreach (var d in dkMoi)
            {
                hoatDong.Add(new HoatDongGanDayVM
                {
                    TieuDe = "Đăng ký lớp học",
                    MoTa = $"{d.HocVien?.HoTen ?? "Học viên"} · {d.LopHoc?.Ten ?? "Lớp học"}",
                    ThoiGianText = d.NgayGui.ToString("dd/MM HH:mm"),
                    MauCham = ""
                });
            }

            var hdMoi = await _db.HoaDons
                .Include(h => h.HocPhi).ThenInclude(hp => hp.HocVien)
                .OrderByDescending(h => h.NgayDong ?? DateTime.MinValue)
                .ThenByDescending(h => h.Id)
                .Take(2)
                .ToListAsync();
            foreach (var h in hdMoi)
            {
                hoatDong.Add(new HoatDongGanDayVM
                {
                    TieuDe = h.TrangThai == TrangThaiHoaDon.DaThanhToan ? "Thanh toán đã xác nhận" : "Hóa đơn chờ xác nhận",
                    MoTa = $"{h.MaHoaDon} · {h.SoTien:N0}đ · {h.HocPhi?.HocVien?.HoTen ?? ""}",
                    ThoiGianText = (h.NgayDong ?? DateTime.Now).ToString("dd/MM HH:mm"),
                    MauCham = "green"
                });
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var tuKhoa = q.Trim().ToLower();
                hoatDong = hoatDong
                    .Where(x => x.TieuDe.ToLower().Contains(tuKhoa) || x.MoTa.ToLower().Contains(tuKhoa))
                    .ToList();
            }

            vm.HoatDongGanDay = hoatDong.Take(5).ToList();
            return View(vm);
        }

        public async Task<IActionResult> LopHoc()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var vm = new AdminLopHocVM
            {
                DanhSachLop = await _db.LopHocs
                    .Include(l => l.KhoaHoc)
                    .Include(l => l.HlvChinh).ThenInclude(h => h.NguoiDung)
                    .OrderByDescending(l => l.Id)
                    .ToListAsync(),
                DangKyChoDuyet = await _db.DangKyLops
                    .Include(d => d.HocVien)
                    .Include(d => d.LopHoc)
                    .Where(d => d.TrangThai == TrangThaiDangKy.ChoDuyet)
                    .OrderByDescending(d => d.NgayGui)
                    .ToListAsync(),
                DanhSachKhoaHoc = await _db.KhoaHocs.Where(k => k.DangMo).OrderBy(k => k.Ten).ToListAsync(),
                DanhSachHlv = await _db.HuanLuyenViens.Include(h => h.NguoiDung).OrderBy(h => h.Id).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoLop(TaoLopInputVM input)
        {
            if (string.IsNullOrWhiteSpace(input.Ten) || input.KhoaHocId <= 0 || input.HlvChinhId <= 0)
            {
                TempData["Loi"] = "Vui lòng nhập tên lớp, chọn khóa học và HLV chính.";
                return RedirectToAction(nameof(LopHoc));
            }

            _db.LopHocs.Add(new LopHoc
            {
                Ten = input.Ten.Trim(),
                KhoaHocId = input.KhoaHocId,
                SiSoToiDa = input.SiSoToiDa > 0 ? input.SiSoToiDa : 20,
                HlvChinhId = input.HlvChinhId,
                HlvTroGiangId = input.HlvTroGiangId > 0 ? input.HlvTroGiangId : null,
                TrangThai = TrangThaiLop.DangMo,
                NgayKhaiGiang = input.NgayKhaiGiang == default ? DateTime.Today : input.NgayKhaiGiang
            });
            await _db.SaveChangesAsync();

            TempData["ThongBao"] = $"Đã tạo lớp học \"{input.Ten.Trim()}\".";
            return RedirectToAction(nameof(LopHoc));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetDangKy(int id, bool chapNhan)
        {
            var dk = await _db.DangKyLops.FirstOrDefaultAsync(d => d.Id == id);
            if (dk == null) return NotFound();

            dk.TrangThai = chapNhan ? TrangThaiDangKy.DaKichHoat : TrangThaiDangKy.TuChoi;
            dk.NgayDuyet = DateTime.Now;
            await _db.SaveChangesAsync();

            TempData["ThongBao"] = chapNhan ? "Đã duyệt đăng ký lớp cho học viên." : "Đã từ chối đăng ký lớp.";
            return RedirectToAction(nameof(LopHoc));
        }

        public async Task<IActionResult> LichSan()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var vm = new AdminLichSanVM
            {
                DanhSachCa = await _db.CaHocs
                    .Include(c => c.LopHoc)
                    .Include(c => c.San)
                    .Include(c => c.Hlv).ThenInclude(h => h.NguoiDung)
                    .OrderByDescending(c => c.GioBatDau)
                    .Take(50)
                    .ToListAsync(),
                DanhSachSan = await _db.Sans.Where(s => s.DangMo).OrderBy(s => s.Id).ToListAsync(),
                DanhSachLop = await _db.LopHocs.Where(l => l.TrangThai == TrangThaiLop.DangMo).OrderBy(l => l.Ten).ToListAsync(),
                DanhSachHlv = await _db.HuanLuyenViens.Include(h => h.NguoiDung).OrderBy(h => h.Id).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoCaHoc(TaoCaHocInputVM input)
        {
            if (input.LopHocId <= 0 || input.SanId <= 0 || input.HlvId <= 0 || input.GioKetThuc <= input.GioBatDau)
            {
                TempData["Loi"] = "Vui lòng chọn đầy đủ lớp, sân, HLV và kiểm tra giờ kết thúc phải lớn hơn giờ bắt đầu.";
                return RedirectToAction(nameof(LichSan));
            }

            var trungSan = await _db.CaHocs.AnyAsync(c =>
                c.SanId == input.SanId &&
                c.TrangThai != TrangThaiCa.DaHuy &&
                c.GioBatDau < input.GioKetThuc &&
                c.GioKetThuc > input.GioBatDau);

            if (trungSan)
            {
                TempData["Loi"] = "Sân tập đã có ca học khác trong khung giờ này.";
                return RedirectToAction(nameof(LichSan));
            }

            _db.CaHocs.Add(new CaHoc
            {
                LopHocId = input.LopHocId,
                SanId = input.SanId,
                HlvId = input.HlvId,
                TroGiangId = input.TroGiangId > 0 ? input.TroGiangId : null,
                GioBatDau = input.GioBatDau,
                GioKetThuc = input.GioKetThuc,
                Loai = string.IsNullOrWhiteSpace(input.Loai) ? LoaiCa.Thuong : input.Loai,
                TrangThai = TrangThaiCa.DuKien
            });
            await _db.SaveChangesAsync();

            TempData["ThongBao"] = "Đã xếp ca học mới thành công.";
            return RedirectToAction(nameof(LichSan));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyCaHoc(int id, string? lyDoHuy)
        {
            var ca = await _db.CaHocs.FirstOrDefaultAsync(c => c.Id == id);
            if (ca == null) return NotFound();

            ca.TrangThai = TrangThaiCa.DaHuy;
            ca.LyDoHuy = string.IsNullOrWhiteSpace(lyDoHuy) ? "Trung tâm thông báo hủy ca" : lyDoHuy.Trim();
            await _db.SaveChangesAsync();

            TempData["ThongBao"] = "Đã cập nhật trạng thái hủy ca học.";
            return RedirectToAction(nameof(LichSan));
        }

        public async Task<IActionResult> HocVien(string? q)
        {
            ViewBag.TenAdmin = LayTenAdmin();
            ViewBag.TuKhoa = q ?? "";
            var query = _db.HocViens
                .Include(h => h.PhuHuynh).ThenInclude(p => p.NguoiDung)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var key = q.Trim().ToLower();
                query = query.Where(h => h.HoTen.ToLower().Contains(key));
            }

            var ds = await query.OrderBy(h => h.HoTen).ToListAsync();
            return View(ds);
        }

        public async Task<IActionResult> HuanLuyenVien()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var ds = await _db.HuanLuyenViens
                .Include(h => h.NguoiDung)
                .OrderBy(h => h.Id)
                .ToListAsync();
            return View(ds);
        }

        public async Task<IActionResult> HocPhi()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var vm = new AdminHocPhiVM
            {
                DanhSachHoaDon = await _db.HoaDons
                    .Include(h => h.HocPhi).ThenInclude(hp => hp.HocVien)
                    .Include(h => h.HocPhi).ThenInclude(hp => hp.LopHoc)
                    .OrderByDescending(h => h.Id)
                    .ToListAsync(),
                DanhSachHocPhi = await _db.HocPhis
                    .Include(h => h.HocVien)
                    .Include(h => h.LopHoc)
                    .OrderByDescending(h => h.Id)
                    .ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanHoaDon(int id)
        {
            var hd = await _db.HoaDons
                .Include(h => h.HocPhi).ThenInclude(hp => hp.LopHoc).ThenInclude(l => l.KhoaHoc)
                .FirstOrDefaultAsync(h => h.Id == id);
            if (hd == null) return NotFound();

            var giaTriCu = $"{hd.TrangThai} | HP:{hd.HocPhi?.TrangThai}";
            hd.TrangThai = TrangThaiHoaDon.DaThanhToan;
            hd.NgayDong = DateTime.Now;

            if (hd.HocPhi != null)
            {
                hd.HocPhi.TrangThai = TrangThaiHocPhi.DangHieuLuc;
                hd.HocPhi.NgayKichHoat ??= DateTime.Now;
                var hanNgay = hd.HocPhi.LopHoc?.KhoaHoc?.HanSuDungNgay ?? 60;
                hd.HocPhi.NgayHetHan ??= DateTime.Now.AddDays(hanNgay > 0 ? hanNgay : 60);
            }

            var adminId = LayNguoiDungIdHienTai();
            if (adminId.HasValue)
            {
                _db.NhatKys.Add(new NhatKy
                {
                    NguoiThaoTacId = adminId.Value,
                    ThoiGian = DateTime.Now,
                    DoiTuong = "HocPhi",
                    DoiTuongId = hd.HocPhiId,
                    GiaTriCu = giaTriCu,
                    GiaTriMoi = $"{hd.TrangThai} | HP:{hd.HocPhi?.TrangThai}"
                });
            }

            await _db.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã xác nhận thanh toán hóa đơn {hd.MaHoaDon}.";
            return RedirectToAction(nameof(HocPhi));
        }

        public async Task<IActionResult> BangLuong(int? thang, int? nam)
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var now = DateTime.Today;
            var t = thang ?? now.Month;
            var n = nam ?? now.Year;

            var vm = new AdminBangLuongVM
            {
                Thang = t,
                Nam = n,
                DanhSachLuong = await _db.BangLuongs
                    .Include(b => b.Hlv).ThenInclude(h => h.NguoiDung)
                    .Where(b => b.Thang == t && b.Nam == n)
                    .OrderBy(b => b.Id)
                    .ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoBangLuongNhap(int thang, int nam)
        {
            var hlvs = await _db.HuanLuyenViens.ToListAsync();
            var caThang = await _db.CaHocs
                .Where(c => c.TrangThai != TrangThaiCa.DaHuy
                         && c.GioBatDau.Month == thang
                         && c.GioBatDau.Year == nam)
                .ToListAsync();

            foreach (var hlv in hlvs)
            {
                var daCo = await _db.BangLuongs
                    .AnyAsync(b => b.HlvId == hlv.Id && b.Thang == thang && b.Nam == nam);
                if (daCo) continue;

                var soCaChinh = caThang.Count(c => c.HlvId == hlv.Id);
                var soCaTroGiang = caThang.Count(c => c.TroGiangId == hlv.Id);
                var tongThuLao = (soCaChinh * hlv.ThuLaoCa) + (soCaTroGiang * hlv.ThuLaoTroGiang);

                _db.BangLuongs.Add(new BangLuong
                {
                    HlvId = hlv.Id,
                    Thang = thang,
                    Nam = nam,
                    SoCa = soCaChinh + soCaTroGiang,
                    TongThuLao = tongThuLao,
                    Thuong = 0,
                    Phat = 0,
                    ThucNhan = tongThuLao,
                    TrangThai = TrangThaiLuong.Nhap
                });
            }

            await _db.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã tạo bảng lương nháp tháng {thang:00}/{nam}.";
            return RedirectToAction(nameof(BangLuong), new { thang, nam });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatLuong(int id, decimal thuong, decimal phat, string trangThai)
        {
            var bl = await _db.BangLuongs.FirstOrDefaultAsync(b => b.Id == id);
            if (bl == null) return NotFound();

            var cu = $"{bl.TrangThai}|Thuong:{bl.Thuong}|Phat:{bl.Phat}|ThucNhan:{bl.ThucNhan}";
            bl.Thuong = thuong < 0 ? 0 : thuong;
            bl.Phat = phat < 0 ? 0 : phat;
            bl.ThucNhan = Math.Max(0, bl.TongThuLao + bl.Thuong - bl.Phat);

            var hopLe = new[] { TrangThaiLuong.Nhap, TrangThaiLuong.ChoDoiSoat, TrangThaiLuong.DaThanhToan };
            if (hopLe.Contains(trangThai))
                bl.TrangThai = trangThai;

            var adminId = LayNguoiDungIdHienTai();
            if (adminId.HasValue)
            {
                _db.NhatKys.Add(new NhatKy
                {
                    NguoiThaoTacId = adminId.Value,
                    ThoiGian = DateTime.Now,
                    DoiTuong = "Luong",
                    DoiTuongId = bl.Id,
                    GiaTriCu = cu,
                    GiaTriMoi = $"{bl.TrangThai}|Thuong:{bl.Thuong}|Phat:{bl.Phat}|ThucNhan:{bl.ThucNhan}"
                });
            }

            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã cập nhật bảng lương và ghi nhật ký.";
            return RedirectToAction(nameof(BangLuong), new { thang = bl.Thang, nam = bl.Nam });
        }

        public async Task<IActionResult> ThongBao()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var vm = new AdminThongBaoVM
            {
                DanhSachThongBao = await _db.ThongBaos
                    .Include(t => t.LopHoc)
                    .OrderByDescending(t => t.NgayTao)
                    .ToListAsync(),
                DanhSachLop = await _db.LopHocs.OrderBy(l => l.Ten).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoThongBao(string loai, string tieuDe, string noiDung, int? lopHocId, DateTime? ngaySuKien)
        {
            if (string.IsNullOrWhiteSpace(tieuDe) || string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["Loi"] = "Vui lòng nhập đầy đủ tiêu đề và nội dung thông báo.";
                return RedirectToAction(nameof(ThongBao));
            }

            _db.ThongBaos.Add(new ThongBao
            {
                Loai = string.IsNullOrWhiteSpace(loai) ? LoaiThongBao.Chung : loai,
                TieuDe = tieuDe.Trim(),
                NoiDung = noiDung.Trim(),
                LopHocId = lopHocId,
                NgaySuKien = ngaySuKien,
                NgayTao = DateTime.Now
            });
            await _db.SaveChangesAsync();

            TempData["ThongBao"] = "Đã đăng thông báo mới.";
            return RedirectToAction(nameof(ThongBao));
        }

        public async Task<IActionResult> GopY()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var ds = await _db.GopYs
                .Include(g => g.NguoiGui)
                .OrderByDescending(g => g.NgayGui)
                .ToListAsync();
            return View(ds);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThaiGopY(int id, string trangThai)
        {
            var gy = await _db.GopYs.FirstOrDefaultAsync(g => g.Id == id);
            if (gy == null) return NotFound();

            var hopLe = new[] { TrangThaiGopY.ChuaDoc, TrangThaiGopY.DangXuLy, TrangThaiGopY.DaGiaiQuyet };
            if (hopLe.Contains(trangThai))
            {
                gy.TrangThai = trangThai;
                await _db.SaveChangesAsync();
                TempData["ThongBao"] = "Đã cập nhật trạng thái góp ý.";
            }
            return RedirectToAction(nameof(GopY));
        }
    }
}