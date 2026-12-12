using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using NguyenNgoKhanhDuy_DH52200571.Services;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers
{
    [VaiTro(VaiTros.Admin)]
    public class AdminController : Controller
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private readonly BongRoContext _db;
        private readonly IEmailService _emailService;

        public AdminController(BongRoContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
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
                .Include(h => h.HocPhi).ThenInclude(hp => hp.HocVien).ThenInclude(hv => hv.PhuHuynh).ThenInclude(p => p.NguoiDung)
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

            // Sĩ số hiện tại = học viên đã kích hoạt + đang chờ đóng học phí (đã giữ chỗ)
            ViewBag.DanhSachHocVien = await _db.HocViens .OrderBy(h => h.HoTen) .ToListAsync();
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

        private static int TinhTuoi(DateTime ngaySinh)
        {
            var homNay = DateTime.Today;
            var tuoi = homNay.Year - ngaySinh.Year;
            if (ngaySinh.Date > homNay.AddYears(-tuoi)) tuoi--;
            return tuoi;
        }

        // FR-02, FR-03: điều kiện để một học viên được ghi danh vào lớp. Trả về thông báo lỗi, hoặc null nếu hợp lệ.
        private async Task<string?> KiemTraGhiDanhAsync(HocVien hocVien, LopHoc lop, int boQuaDangKyId)
        {
            if (lop.TrangThai != TrangThaiLop.DangMo)
                return "Lớp này không còn nhận học viên.";

            if (TinhTuoi(hocVien.NgaySinh) < 18 && hocVien.NgayDongYPhuHuynh == null)
                return $"Học viên {hocVien.HoTen} dưới 18 tuổi, cần ghi nhận phụ huynh đồng ý trước khi ghi danh.";

            var daChiem = await _db.DangKyLops.CountAsync(d =>
                d.LopHocId == lop.Id && d.Id != boQuaDangKyId &&
                (d.TrangThai == TrangThaiDangKy.DaKichHoat || d.TrangThai == TrangThaiDangKy.ChoHocPhi));

            if (daChiem >= lop.SiSoToiDa)
                return $"Lớp {lop.Ten} đã đủ sĩ số tối đa ({daChiem}/{lop.SiSoToiDa}).";

            return null;
        }

        private async Task<string> TaoMaHoaDonAsync()
        {
            var cacMa = await _db.HoaDons.Select(h => h.MaHoaDon).ToListAsync();
            var max = 0;
            foreach (var ma in cacMa)
                if (ma.Length > 2 && int.TryParse(ma.Substring(2), out var so) && so > max) max = so;
            return $"HD{max + 1:0000}";
        }

        // Ghi danh học viên vào lớp: bị từ chối nếu vượt sĩ số hoặc thiếu đồng ý của phụ huynh (FR-02, FR-03)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> GhiDanh(int hocVienId, int lopHocId)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var hv = await _db.HocViens.FirstOrDefaultAsync(h => h.Id == hocVienId);
            var lop = await _db.LopHocs.FirstOrDefaultAsync(l => l.Id == lopHocId);
            if (hv == null || lop == null)
            {
                TempData["Loi"] = "Vui lòng chọn học viên và lớp học.";
                return RedirectToAction(nameof(LopHoc));
            }

            var daCo = await _db.DangKyLops.AnyAsync(d =>
                d.HocVienId == hocVienId && d.LopHocId == lopHocId && d.TrangThai != TrangThaiDangKy.TuChoi);
            if (daCo)
            {
                TempData["Loi"] = "Học viên này đã có đăng ký trong lớp.";
                return RedirectToAction(nameof(LopHoc));
            }

            var loi = await KiemTraGhiDanhAsync(hv, lop, 0);
            if (loi != null)
            {
                TempData["Loi"] = loi;
                return RedirectToAction(nameof(LopHoc));
            }

            _db.DangKyLops.Add(new DangKyLop
            {
                HocVienId = hocVienId,
                LopHocId = lopHocId,
                TrangThai = TrangThaiDangKy.ChoDuyet,
                NgayGui = DateTime.Now
            });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["ThongBao"] = $"Đã ghi danh {hv.HoTen} vào {lop.Ten}, chờ duyệt.";
            return RedirectToAction(nameof(LopHoc));
        }

        // Duyệt: kiểm tra lại đồng ý + sĩ số, chuyển sang "chờ học phí" và lập học phí + hóa đơn chờ xác nhận.
        // Học viên chỉ được kích hoạt (vào danh sách điểm danh) sau khi Admin xác nhận hóa đơn.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetDangKy(int id, bool chapNhan)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var dk = await _db.DangKyLops
                .Include(d => d.HocVien)
                .Include(d => d.LopHoc).ThenInclude(l => l.KhoaHoc)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (dk == null) return NotFound();

            if (dk.TrangThai != TrangThaiDangKy.ChoDuyet)
            {
                TempData["Loi"] = "Đăng ký này đã được xử lý trước đó.";
                return RedirectToAction(nameof(LopHoc));
            }

            if (!chapNhan)
            {
                dk.TrangThai = TrangThaiDangKy.TuChoi;
                dk.NgayDuyet = DateTime.Now;
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                TempData["ThongBao"] = "Đã từ chối đăng ký lớp.";
                return RedirectToAction(nameof(LopHoc));
            }

            var loi = await KiemTraGhiDanhAsync(dk.HocVien, dk.LopHoc, dk.Id);
            if (loi != null)
            {
                TempData["Loi"] = loi;
                return RedirectToAction(nameof(LopHoc));
            }

            dk.TrangThai = TrangThaiDangKy.ChoHocPhi;
            dk.NgayDuyet = DateTime.Now;

            var hocPhiCho = await _db.HocPhis.FirstOrDefaultAsync(h =>
                h.HocVienId == dk.HocVienId && h.LopHocId == dk.LopHocId && h.TrangThai == TrangThaiHocPhi.ChoThanhToan);
            if (hocPhiCho == null)
            {
                var khoa = dk.LopHoc.KhoaHoc;
                hocPhiCho = new HocPhi
                {
                    HocVienId = dk.HocVienId,
                    LopHocId = dk.LopHocId,
                    TongSoBuoi = khoa.TongSoBuoi,
                    SoBuoiConLai = khoa.TongSoBuoi,
                    TrangThai = TrangThaiHocPhi.ChoThanhToan
                };
                _db.HocPhis.Add(hocPhiCho);
                _db.HoaDons.Add(new HoaDon
                {
                    HocPhi = hocPhiCho,
                    MaHoaDon = await TaoMaHoaDonAsync(),
                    SoTien = khoa.DonGia,
                    TrangThai = TrangThaiHoaDon.ChoXacNhan
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["ThongBao"] = "Đã duyệt đăng ký. Hóa đơn học phí đang chờ xác nhận thanh toán.";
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

            // Kiểm tra và ghi trong cùng một giao dịch Serializable để hai yêu cầu đồng thời không cùng lọt qua
            await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var loiTrung = await KiemTraTrungCaAsync(input);
            if (loiTrung != null)
            {
                TempData["Loi"] = loiTrung;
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
            await tx.CommitAsync();

            TempData["ThongBao"] = "Đã xếp ca học mới thành công.";
            return RedirectToAction(nameof(LichSan));
        }

        private async Task<string?> KiemTraTrungCaAsync(TaoCaHocInputVM input)
        {
            var loi = new List<string>();

            if (!await _db.Sans.AnyAsync(s => s.Id == input.SanId && s.DangMo))
                loi.Add("Sân tập không tồn tại hoặc đã đóng.");
            if (!await _db.LopHocs.AnyAsync(l => l.Id == input.LopHocId && l.TrangThai == TrangThaiLop.DangMo))
                loi.Add("Lớp học không tồn tại hoặc đã đóng.");
            if (!await _db.HuanLuyenViens.AnyAsync(h => h.Id == input.HlvId))
                loi.Add("Huấn luyện viên không tồn tại.");
            if (input.TroGiangId.HasValue && input.TroGiangId.Value > 0 && input.TroGiangId == input.HlvId)
                loi.Add("HLV chính và trợ giảng phải là hai người khác nhau.");

            if (loi.Count > 0)
                return string.Join(" ", loi);

            var trung = _db.CaHocs.Where(c =>
                c.Id != input.Id &&
                c.TrangThai != TrangThaiCa.DaHuy &&
                c.GioBatDau < input.GioKetThuc &&
                c.GioKetThuc > input.GioBatDau);

            var caTrungSan = await trung
                .Where(c => c.SanId == input.SanId)
                .Select(c => c.San.Ten)
                .FirstOrDefaultAsync();
            if (caTrungSan != null)
                loi.Add($"{caTrungSan} đã có ca học khác trong khung giờ này.");

            var hlvIds = new[] { input.HlvId, input.TroGiangId ?? 0 };
            var caTrungHlv = await trung
                .Where(c => hlvIds.Contains(c.HlvId) || (c.TroGiangId.HasValue && hlvIds.Contains(c.TroGiangId.Value)))
                .Select(c => new
                {
                    HlvChinh = c.Hlv.NguoiDung.HoTen,
                    TroGiang = c.TroGiang == null ? null : c.TroGiang.NguoiDung.HoTen
                })
                .FirstOrDefaultAsync();
            if (caTrungHlv != null)
            {
                var tenTrung = caTrungHlv.HlvChinh;
                if (!string.IsNullOrWhiteSpace(caTrungHlv.TroGiang) && hlvIds.Contains(input.TroGiangId ?? 0))
                    tenTrung = caTrungHlv.TroGiang;
                loi.Add($"HLV/trợ giảng {tenTrung} đã có ca dạy khác trong khung giờ này.");
            }

            return loi.Count == 0 ? null : string.Join(" ", loi);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaCaHoc(TaoCaHocInputVM input)
        {
            if (input.Id <= 0 || input.GioKetThuc <= input.GioBatDau)
            {
                TempData["Loi"] = "Thông tin ca học không hợp lệ.";
                return RedirectToAction(nameof(LichSan));
            }

            await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var ca = await _db.CaHocs.FirstOrDefaultAsync(c => c.Id == input.Id);
            if (ca == null) return NotFound();
            if (ca.TrangThai == TrangThaiCa.DaHuy)
            {
                TempData["Loi"] = "Không thể sửa ca đã hủy.";
                return RedirectToAction(nameof(LichSan));
            }

            var loiTrung = await KiemTraTrungCaAsync(input);
            if (loiTrung != null)
            {
                TempData["Loi"] = loiTrung;
                return RedirectToAction(nameof(LichSan));
            }

            ca.LopHocId = input.LopHocId;
            ca.SanId = input.SanId;
            if (input.Loai == LoaiCa.DayThay && ca.HlvId != input.HlvId)
                ca.HlvGocId ??= ca.HlvId;
            else if (input.Loai != LoaiCa.DayThay)
                ca.HlvGocId = null;
            ca.HlvId = input.HlvId;
            ca.TroGiangId = input.TroGiangId > 0 ? input.TroGiangId : null;
            ca.GioBatDau = input.GioBatDau;
            ca.GioKetThuc = input.GioKetThuc;
            ca.Loai = string.IsNullOrWhiteSpace(input.Loai) ? LoaiCa.Thuong : input.Loai;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["ThongBao"] = "Đã cập nhật lịch học và huấn luyện viên cho ca.";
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
                .Include(h => h.PhuHuynh)
                .ThenInclude(p => p.NguoiDung)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var key = q.Trim().ToLower();
                query = query.Where(h => h.HoTen.ToLower().Contains(key));
            }

            var vm = new AdminHocVienVM
            {
                DanhSach = await query
                    .OrderBy(h => h.HoTen)
                    .ToListAsync(),

                DanhSachPhuHuynh = await _db.PhuHuynhs
                    .Include(p => p.NguoiDung)
                    .OrderBy(p => p.NguoiDung.HoTen)
                    .ToListAsync(),

                TuKhoa = q ?? ""
            };

            // Lấy danh sách đăng ký học thử
            ViewBag.DanhSachHocThu = await _db.DangKyHocThus
                .Include(d => d.LopHoc)
                .OrderByDescending(d => d.NgayGui)
                .ToListAsync();

            return View(vm);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuHocVien(HocVienInputVM input)
        {
            if (string.IsNullOrWhiteSpace(input.HoTen) || input.PhuHuynhId <= 0)
            {
                TempData["Loi"] = "Vui lòng nhập họ tên và chọn phụ huynh.";
                return RedirectToAction(nameof(HocVien));
            }

            HocVien? hocVien = input.Id > 0 ? await _db.HocViens.FindAsync(input.Id) : null;
            if (hocVien == null)
            {
                hocVien = new HocVien();
                _db.HocViens.Add(hocVien);
            }

            hocVien.PhuHuynhId = input.PhuHuynhId;
            hocVien.HoTen = input.HoTen.Trim();
            hocVien.NgaySinh = input.NgaySinh == default ? DateTime.Today.AddYears(-10) : input.NgaySinh;
            hocVien.SoDienThoai = string.IsNullOrWhiteSpace(input.SoDienThoai) ? null : input.SoDienThoai.Trim();
            if (input.DongYPhuHuynh)
                hocVien.NgayDongYPhuHuynh ??= DateTime.Now;
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = input.Id > 0 ? "Đã cập nhật học viên." : "Đã thêm học viên mới.";
            return RedirectToAction(nameof(HocVien));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaHocVien(int id)
        {
            var hocVien = await _db.HocViens.FindAsync(id);
            if (hocVien == null) return NotFound();
            var dangSuDung = await _db.DangKyLops.AnyAsync(x => x.HocVienId == id)
                || await _db.HocPhis.AnyAsync(x => x.HocVienId == id)
                || await _db.DiemDanhs.AnyAsync(x => x.HocVienId == id);
            if (dangSuDung)
            {
                TempData["Loi"] = "Không thể xóa học viên đã phát sinh đăng ký, học phí hoặc điểm danh.";
                return RedirectToAction(nameof(HocVien));
            }
            _db.HocViens.Remove(hocVien);
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa học viên.";
            return RedirectToAction(nameof(HocVien));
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

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuHuanLuyenVien(HuanLuyenVienInputVM input)
        {
            if (string.IsNullOrWhiteSpace(input.HoTen) || string.IsNullOrWhiteSpace(input.TenDangNhap))
            {
                TempData["Loi"] = "Vui lòng nhập họ tên và tên đăng nhập.";
                return RedirectToAction(nameof(HuanLuyenVien));
            }

            HuanLuyenVien? hlv = input.Id > 0
                ? await _db.HuanLuyenViens.Include(x => x.NguoiDung).FirstOrDefaultAsync(x => x.Id == input.Id)
                : null;
            var userNameExists = await _db.NguoiDungs.AnyAsync(x => x.TenDangNhap == input.TenDangNhap.Trim() && (hlv == null || x.Id != hlv.NguoiDungId));
            if (userNameExists)
            {
                TempData["Loi"] = "Tên đăng nhập đã tồn tại.";
                return RedirectToAction(nameof(HuanLuyenVien));
            }

            if (hlv == null)
            {
                var user = new NguoiDung { HoTen = input.HoTen.Trim(), TenDangNhap = input.TenDangNhap.Trim(), VaiTro = VaiTros.Hlv, SoDienThoai = input.SoDienThoai, DaDuyet = true };
                user.MatKhauHash = new PasswordHasher<NguoiDung>().HashPassword(user, "12345678");
                _db.NguoiDungs.Add(user);
                hlv = new HuanLuyenVien { NguoiDung = user };
                _db.HuanLuyenViens.Add(hlv);
            }
            else
            {
                hlv.NguoiDung.HoTen = input.HoTen.Trim();
                hlv.NguoiDung.TenDangNhap = input.TenDangNhap.Trim();
                hlv.NguoiDung.SoDienThoai = input.SoDienThoai;
            }
            hlv.ThuLaoCa = input.ThuLaoCa < 0 ? 0 : input.ThuLaoCa;
            hlv.ThuLaoTroGiang = input.ThuLaoTroGiang < 0 ? 0 : input.ThuLaoTroGiang;
            hlv.TaiKhoanNganHang = input.TaiKhoanNganHang;
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = input.Id > 0 ? "Đã cập nhật huấn luyện viên." : "Đã thêm huấn luyện viên. Mật khẩu mặc định: 12345678.";
            return RedirectToAction(nameof(HuanLuyenVien));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaHuanLuyenVien(int id)
        {
            var hlv = await _db.HuanLuyenViens.Include(x => x.NguoiDung).FirstOrDefaultAsync(x => x.Id == id);
            if (hlv == null) return NotFound();
            var dangSuDung = await _db.LopHocs.AnyAsync(x => x.HlvChinhId == id || x.HlvTroGiangId == id)
                || await _db.CaHocs.AnyAsync(x => x.HlvId == id || x.TroGiangId == id || x.HlvGocId == id)
                || await _db.BangLuongs.AnyAsync(x => x.HlvId == id);
            if (dangSuDung)
            {
                TempData["Loi"] = "Không thể xóa HLV đang được sử dụng trong lớp học, ca học hoặc bảng lương.";
                return RedirectToAction(nameof(HuanLuyenVien));
            }
            _db.HuanLuyenViens.Remove(hlv);
            _db.NguoiDungs.Remove(hlv.NguoiDung);
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa huấn luyện viên.";
            return RedirectToAction(nameof(HuanLuyenVien));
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
    .Include(h => h.HocPhi).ThenInclude(hp => hp.HocVien).ThenInclude(hv => hv.PhuHuynh).ThenInclude(ph => ph.NguoiDung)
    .FirstOrDefaultAsync(h => h.Id == id);
            if (hd == null) return NotFound();

            if (hd.TrangThai == TrangThaiHoaDon.DaThanhToan)
            {
                TempData["Loi"] = $"Hóa đơn {hd.MaHoaDon} đã được xác nhận trước đó.";
                return RedirectToAction(nameof(HocPhi));
            }

            var giaTriCu = $"{hd.TrangThai} | HP:{hd.HocPhi?.TrangThai}";
            hd.TrangThai = TrangThaiHoaDon.DaThanhToan;
            hd.NgayDong = DateTime.Now;

            // Đã đóng học phí: kích hoạt đăng ký lớp để học viên vào danh sách điểm danh
            if (hd.HocPhi != null)
            {
                var dkCho = await _db.DangKyLops.Where(d =>
                    d.HocVienId == hd.HocPhi.HocVienId &&
                    d.LopHocId == hd.HocPhi.LopHocId &&
                    d.TrangThai == TrangThaiDangKy.ChoHocPhi).ToListAsync();
                foreach (var d in dkCho) d.TrangThai = TrangThaiDangKy.DaKichHoat;
            }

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
            var email = hd.HocPhi?.HocVien?.PhuHuynh?.NguoiDung?.Email;
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    await _emailService.SendAsync(
                        email,
                        "Xác nhận thanh toán học phí",
                        $"<h2>Thanh toán học phí thành công</h2><p>Học viên: <b>{System.Net.WebUtility.HtmlEncode(hd.HocPhi!.HocVien.HoTen)}</b></p><p>Mã hóa đơn: <b>{System.Net.WebUtility.HtmlEncode(hd.MaHoaDon)}</b></p><p>Số tiền: <b>{hd.SoTien:N0} VNĐ</b></p>");
                }
                catch
                {
                    TempData["Loi"] = "Đã xác nhận hóa đơn nhưng chưa gửi được email thông báo.";
                }
            }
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

        // FR-02: ghi nhận phụ huynh đồng ý cho học viên dưới 18 tuổi
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> GhiNhanDongY(int id)
        {
            var hv = await _db.HocViens.FirstOrDefaultAsync(h => h.Id == id);
            if (hv == null) return NotFound();
            hv.NgayDongYPhuHuynh ??= DateTime.Now;
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã ghi nhận phụ huynh đồng ý cho {hv.HoTen}.";
            return RedirectToAction(nameof(HocVien));
        }

        // FR-09: sĩ số theo lớp, chuyên cần theo tháng, tổng thu theo tháng và công nợ. Tất cả tính từ dữ liệu.
        public async Task<IActionResult> BaoCao(int? thang, int? nam)
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var homNay = DateTime.Today;
            var t = thang.HasValue && thang.Value >= 1 && thang.Value <= 12 ? thang.Value : homNay.Month;
            var n = nam.HasValue && nam.Value >= 2020 && nam.Value <= 2100 ? nam.Value : homNay.Year;
            var dau = new DateTime(n, t, 1);
            var cuoi = dau.AddMonths(1);

            var lops = await _db.LopHocs.OrderBy(l => l.Ten).ToListAsync();

            var dangKy = await _db.DangKyLops
                .Where(d => d.TrangThai == TrangThaiDangKy.DaKichHoat)
                .GroupBy(d => d.LopHocId)
                .Select(g => new { LopHocId = g.Key, SoLuong = g.Count() })
                .ToListAsync();

            var diemDanh = await _db.DiemDanhs
                .Where(d => d.CaHoc.GioBatDau >= dau && d.CaHoc.GioBatDau < cuoi)
                .Select(d => new { d.CaHoc.LopHocId, d.TrangThai })
                .ToListAsync();

            var hoaDon = await _db.HoaDons
                .Select(h => new
                {
                    h.HocPhi.LopHocId,
                    h.HocPhi.HocVienId,
                    HoTenHocVien = h.HocPhi.HocVien.HoTen,
                    TenLop = h.HocPhi.LopHoc.Ten,
                    h.SoTien,
                    h.TrangThai,
                    h.NgayDong
                })
                .ToListAsync();

            var vm = new BaoCaoVM { Thang = t, Nam = n };
            foreach (var lop in lops)
            {
                var siSo = dangKy.Where(x => x.LopHocId == lop.Id).Select(x => x.SoLuong).FirstOrDefault();
                vm.SiSoTheoLop.Add(new SiSoLopVM { TenLop = lop.Ten, SiSo = siSo, ToiDa = lop.SiSoToiDa });

                var dd = diemDanh.Where(x => x.LopHocId == lop.Id).ToList();
                vm.ChuyenCan.Add(new ChuyenCanLopVM
                {
                    TenLop = lop.Ten,
                    SoLuot = dd.Count,
                    CoMat = dd.Count(x => x.TrangThai == TrangThaiDiemDanh.CoMat),
                    VangCoPhep = dd.Count(x => x.TrangThai == TrangThaiDiemDanh.VangCoPhep),
                    VangKhongPhep = dd.Count(x => x.TrangThai == TrangThaiDiemDanh.VangKhongPhep)
                });

                var hd = hoaDon.Where(x => x.LopHocId == lop.Id).ToList();
                var phaiThu = hd.Sum(x => x.SoTien);
                var daThu = hd.Where(x => x.TrangThai == TrangThaiHoaDon.DaThanhToan).Sum(x => x.SoTien);
                vm.CongNoTheoLop.Add(new CongNoLopVM { TenLop = lop.Ten, PhaiThu = phaiThu, DaThu = daThu });
            }

            vm.CongNoTheoHocVien = hoaDon
                .GroupBy(x => new { x.HocVienId, x.HoTenHocVien, x.TenLop })
                .Select(g => new CongNoHocVienVM
                {
                    HoTen = g.Key.HoTenHocVien,
                    TenLop = g.Key.TenLop,
                    PhaiThu = g.Sum(x => x.SoTien),
                    DaThu = g.Where(x => x.TrangThai == TrangThaiHoaDon.DaThanhToan).Sum(x => x.SoTien)
                })
                .Where(x => x.PhaiThu > x.DaThu)
                .OrderByDescending(x => x.PhaiThu - x.DaThu)
                .ToList();

            vm.TongThuThang = hoaDon
                .Where(x => x.TrangThai == TrangThaiHoaDon.DaThanhToan && x.NgayDong.HasValue
                            && x.NgayDong.Value >= dau && x.NgayDong.Value < cuoi)
                .Sum(x => x.SoTien);
            vm.TongPhaiThu = vm.CongNoTheoLop.Sum(x => x.PhaiThu);
            vm.TongDaThu = vm.CongNoTheoLop.Sum(x => x.DaThu);

            var luongThang = await _db.BangLuongs
                .Where(b => b.Thang == t && b.Nam == n)
                .Select(b => new { b.SoCa, b.ThucNhan })
                .ToListAsync();
            vm.TongCaDay = luongThang.Sum(x => x.SoCa);
            vm.TongChiLuong = luongThang.Sum(x => x.ThucNhan);

            return View(vm);
        }

        // FR-07: Admin xem danh sách đăng ký học thử và chuyển trạng thái
        public async Task<IActionResult> HocThu()
        {
            ViewBag.TenAdmin = LayTenAdmin();
            var ds = await _db.DangKyHocThus
                .Include(d => d.LopHoc)
                .OrderByDescending(d => d.NgayGui)
                .ToListAsync();
            return View(ds);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHocThu(int id, string trangThai)
        {
            // Các trạng thái được sử dụng trong giao diện quản lý học thử
            string[] danhSachTrangThai =
            {
        "Chờ xử lý",
        "Đã liên hệ",
        "Đã xếp lớp",
        "Từ chối"
    };

            if (string.IsNullOrWhiteSpace(trangThai)
                || !danhSachTrangThai.Contains(trangThai))
            {
                TempData["Loi"] = "Trạng thái không hợp lệ.";
                return RedirectToAction(nameof(HocThu));
            }

            var d = await _db.DangKyHocThus
                .FirstOrDefaultAsync(x => x.Id == id);

            if (d == null)
                return NotFound();

            d.TrangThai = trangThai;

            await _db.SaveChangesAsync();

            TempData["ThongBao"] = "Đã cập nhật trạng thái đăng ký học thử.";

            return RedirectToAction(nameof(HocThu));
        }
 
        // Trang chi tiết lớp học được giữ lại từ phiên bản hiện tại.
        public async Task<IActionResult> ChiTietLopHoc(int id)
        {
            var lop = await _db.LopHocs
                .Include(l => l.KhoaHoc)
                .Include(l => l.HlvChinh).ThenInclude(h => h.NguoiDung)
                .Include(l => l.HlvTroGiang).ThenInclude(h => h!.NguoiDung)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (lop == null) return NotFound();

            var dsDangKy = await _db.DangKyLops
                .Include(d => d.HocVien)
                .Where(d => d.LopHocId == id)
                .OrderBy(d => d.HocVien.HoTen)
                .ToListAsync();

            var dsCa = await _db.CaHocs
                .Include(c => c.San)
                .Include(c => c.Hlv).ThenInclude(h => h.NguoiDung)
                .Where(c => c.LopHocId == id)
                .OrderBy(c => c.GioBatDau)
                .ToListAsync();

            return View(new ChiTietLopHocVM
            {
                LopHoc = lop,
                SoHocVien = dsDangKy.Count(d => d.TrangThai == TrangThaiDangKy.DaKichHoat),
                DanhSachKhoaHoc = await _db.KhoaHocs.Where(k => k.DangMo).OrderBy(k => k.Ten).ToListAsync(),
                DanhSachHlv = await _db.HuanLuyenViens.Include(h => h.NguoiDung).OrderBy(h => h.NguoiDung.HoTen).ToListAsync(),
                DanhSachDangKy = dsDangKy,
                DanhSachCaHoc = dsCa
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaLopHoc(TaoLopInputVM input)
        {
            var lop = await _db.LopHocs.FirstOrDefaultAsync(l => l.Id == input.Id);
            if (lop == null) return NotFound();

            var soHocVien = await _db.DangKyLops.CountAsync(d =>
                d.LopHocId == input.Id && d.TrangThai == TrangThaiDangKy.DaKichHoat);

            if (string.IsNullOrWhiteSpace(input.Ten) || input.Ten.Trim().Length > 100 || input.KhoaHocId <= 0 || input.HlvChinhId <= 0)
            {
                TempData["Loi"] = "Thông tin lớp học không hợp lệ.";
                return RedirectToAction(nameof(ChiTietLopHoc), new { id = input.Id });
            }

            if (input.SiSoToiDa < soHocVien || input.SiSoToiDa > 50)
            {
                TempData["Loi"] = $"Sĩ số tối đa phải từ {soHocVien} đến 50.";
                return RedirectToAction(nameof(ChiTietLopHoc), new { id = input.Id });
            }

            if (!await _db.KhoaHocs.AnyAsync(k => k.Id == input.KhoaHocId && k.DangMo)
                || !await _db.HuanLuyenViens.AnyAsync(h => h.Id == input.HlvChinhId))
            {
                TempData["Loi"] = "Khóa học hoặc HLV chính không hợp lệ.";
                return RedirectToAction(nameof(ChiTietLopHoc), new { id = input.Id });
            }

            if (input.HlvTroGiangId.HasValue && input.HlvTroGiangId.Value > 0)
            {
                if (input.HlvTroGiangId == input.HlvChinhId
                    || !await _db.HuanLuyenViens.AnyAsync(h => h.Id == input.HlvTroGiangId.Value))
                {
                    TempData["Loi"] = "HLV chính và trợ giảng phải là hai người khác nhau và tồn tại.";
                    return RedirectToAction(nameof(ChiTietLopHoc), new { id = input.Id });
                }
            }

            lop.Ten = input.Ten.Trim();
            lop.KhoaHocId = input.KhoaHocId;
            lop.SiSoToiDa = input.SiSoToiDa;
            lop.HlvChinhId = input.HlvChinhId;
            lop.HlvTroGiangId = input.HlvTroGiangId > 0 ? input.HlvTroGiangId : null;
            lop.NgayKhaiGiang = input.NgayKhaiGiang == default ? lop.NgayKhaiGiang : input.NgayKhaiGiang;

            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã cập nhật thông tin lớp học.";
            return RedirectToAction(nameof(ChiTietLopHoc), new { id = input.Id });
        }

    }
}   