using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using GiaoAnEntity = NguyenNgoKhanhDuy_DH52200571.Models.Entities.GiaoAn;
using DiemDanhEntity = NguyenNgoKhanhDuy_DH52200571.Models.Entities.DiemDanh;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers;

[VaiTro(VaiTros.Hlv)]
public class CoachController : Controller
{
    private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
    private const int GioMoSauKhiKetThuc = 24;   // điểm danh mở từ lúc ca bắt đầu đến hết 24 giờ sau khi ca kết thúc
    private readonly BongRoContext _db;

    public CoachController(BongRoContext db)
    {
        _db = db;
    }

    // ---------- Tiện ích ----------

    // Lấy HLV theo tài khoản đang đăng nhập. KHÔNG lấy "HLV đầu tiên" khi thiếu phiên, tránh xem nhầm dữ liệu người khác.
    private async Task<HuanLuyenVien?> LayHlvHienTaiAsync()
    {
        var nguoiDungId = HttpContext.Session.GetInt32("UserId");
        if (!nguoiDungId.HasValue) return null;

        return await _db.HuanLuyenViens
            .Include(h => h.NguoiDung)
            .FirstOrDefaultAsync(h => h.NguoiDungId == nguoiDungId.Value);
    }

    // Các lớp mà HLV này phụ trách (chính hoặc trợ giảng)
    private IQueryable<LopHoc> LopCuaHlv(int hlvId) =>
        _db.LopHocs.Where(l => l.HlvChinhId == hlvId || l.HlvTroGiangId == hlvId);

    private static string GioText(CaHoc c) =>
        $"{c.GioBatDau:HH:mm} – {c.GioKetThuc:HH:mm}";

    private static bool CaDangMoDiemDanh(CaHoc c, DateTime bayGio) =>
        c.TrangThai != TrangThaiCa.DaHuy
        && c.GioBatDau <= bayGio
        && c.GioKetThuc.AddHours(GioMoSauKhiKetThuc) >= bayGio;

    private static string NhanLoaiThongBao(string loai) => loai switch
    {
        LoaiThongBao.NghiHoc => "Nghỉ học",
        LoaiThongBao.GiaiDau => "Giải đấu",
        _ => "Thông báo chung"
    };

    private async Task<List<LopOptionVM>> LayLopOptionsAsync(int hlvId) =>
        await LopCuaHlv(hlvId)
            .OrderBy(l => l.Ten)
            .Select(l => new LopOptionVM { Id = l.Id, Ten = l.Ten })
            .ToListAsync();

    // ---------- Trang chủ HLV ----------
    public async Task<IActionResult> Index()
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null)
        {
            TempData["Loi"] = "Tài khoản này chưa có hồ sơ huấn luyện viên. Vui lòng liên hệ quản trị viên.";
            return View(new HlvTrangChuVM
            {
                HoTen = HttpContext.Session.GetString("HoTen") ?? "Huấn luyện viên"
            });
        }

        var bayGio = DateTime.Now;
        var homNay = DateTime.Today;

        // Lịch dạy 8 ngày tới (HLV chính hoặc trợ giảng của ca)
        var cas = await _db.CaHocs
            .Include(c => c.LopHoc)
            .Include(c => c.San)
            .Where(c => (c.HlvId == hlv.Id || c.TroGiangId == hlv.Id)
                        && c.GioBatDau >= homNay && c.GioBatDau < homNay.AddDays(8))
            .OrderBy(c => c.GioBatDau)
            .ToListAsync();

        var lichDay = cas.Select(c => new LichDayItemVM
        {
            CaId = c.Id,
            Ngay = c.GioBatDau.ToString("dddd, dd/MM", Vi),
            Gio = GioText(c),
            TenLop = c.LopHoc.Ten,
            San = c.San.Ten,
            VaiTro = c.HlvId == hlv.Id ? "HLV chính" : "Trợ giảng",
            NhanCa = c.Loai == LoaiCa.Bu ? "Ca bù" : c.Loai == LoaiCa.DayThay ? "Dạy thay" : "",
            DaHuy = c.TrangThai == TrangThaiCa.DaHuy,
            LyDoHuy = c.LyDoHuy
        }).ToList();

        // Ca đang trong khung giờ mở điểm danh
        var caMo = await TimCaDangMoAsync(hlv.Id, bayGio);

        // Thông báo: toàn trung tâm + các lớp của HLV
        var lopIds = await LopCuaHlv(hlv.Id).Select(l => l.Id).ToListAsync();
        var thongBaos = await _db.ThongBaos
            .Include(t => t.LopHoc)
            .Where(t => t.LopHocId == null || lopIds.Contains(t.LopHocId.Value))
            .OrderByDescending(t => t.NgayTao)
            .Take(10)
            .ToListAsync();

        var vm = new HlvTrangChuVM
        {
            HoTen = hlv.NguoiDung.HoTen,
            CaDiemDanhId = caMo?.Id,
            TenCaDiemDanh = caMo == null ? "" : $"{caMo.LopHoc.Ten} · {caMo.San.Ten} · {caMo.GioBatDau:dd/MM} {GioText(caMo)}",
            LichDay = lichDay,
            ThongBaos = thongBaos.Select(t => new ThongBaoItemVM
            {
                Loai = t.Loai,
                NhanLoai = NhanLoaiThongBao(t.Loai),
                TieuDe = t.TieuDe,
                NoiDung = t.NoiDung,
                NgaySuKien = t.NgaySuKien?.ToString("dd/MM/yyyy", Vi),
                PhamVi = t.LopHoc == null ? "Toàn trung tâm" : t.LopHoc.Ten,
                NgayDang = t.NgayTao.ToString("dd/MM/yyyy", Vi)
            }).ToList()
        };
        return View(vm);
    }

    private async Task<CaHoc?> TimCaDangMoAsync(int hlvId, DateTime bayGio)
    {
        var gioMoSom = bayGio.AddHours(-GioMoSauKhiKetThuc);
        return await _db.CaHocs
            .Include(c => c.LopHoc)
            .Include(c => c.San)
            .Where(c => (c.HlvId == hlvId || c.TroGiangId == hlvId)
                        && c.TrangThai != TrangThaiCa.DaHuy
                        && c.GioBatDau <= bayGio
                        && c.GioKetThuc >= gioMoSom)
            .OrderByDescending(c => c.GioBatDau)
            .FirstOrDefaultAsync();
    }

    // ---------- Điểm danh (FR-05) ----------
    // caHocId có thể bỏ trống (bấm từ thanh menu dưới): lấy ca đang mở của HLV.
    public async Task<IActionResult> DiemDanh(int? caHocId)
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var bayGio = DateTime.Now;
        CaHoc? ca;
        if (caHocId.HasValue)
        {
            ca = await _db.CaHocs.Include(c => c.LopHoc).Include(c => c.San)
                .FirstOrDefaultAsync(c => c.Id == caHocId.Value);
            if (ca == null) return NotFound();
            // Quyền sở hữu: chỉ HLV của ca đó (NFR-02)
            if (ca.HlvId != hlv.Id && ca.TroGiangId != hlv.Id) return StatusCode(StatusCodes.Status403Forbidden);
        }
        else
        {
            ca = await TimCaDangMoAsync(hlv.Id, bayGio);
        }

        if (ca == null || !CaDangMoDiemDanh(ca, bayGio))
        {
            if (ca != null)
                TempData["Loi"] = "Ca này chưa mở hoặc đã quá 24 giờ sau khi kết thúc nên không thể điểm danh.";
            return View(new DiemDanhPageVM { Ca = null });
        }

        var hocViens = await _db.DangKyLops
            .Where(d => d.LopHocId == ca.LopHocId && d.TrangThai == TrangThaiDangKy.DaKichHoat)
            .Select(d => d.HocVien)
            .OrderBy(h => h.HoTen)
            .ToListAsync();

        var daDiemDanh = await _db.DiemDanhs
            .Where(d => d.CaHocId == ca.Id)
            .ToDictionaryAsync(d => d.HocVienId);

        var ngayTap = ca.GioBatDau.Date;
        var giaoAn = await _db.GiaoAns
            .FirstOrDefaultAsync(g => g.LopHocId == ca.LopHocId && g.NgayTap == ngayTap);

        var vm = new DiemDanhPageVM
        {
            Ca = new CaHienTaiVM
            {
                CaId = ca.Id,
                TenLop = ca.LopHoc.Ten,
                San = ca.San.Ten,
                Gio = $"{ca.GioBatDau:dd/MM/yyyy} · {GioText(ca)}"
            },
            LopHocId = ca.LopHocId,
            NgayCa = ngayTap.ToString("yyyy-MM-dd"),
            NhanGiaoAn = $"Buổi ngày {ngayTap:dd/MM/yyyy}",
            GiaoAn = giaoAn == null ? null : ToGiaoAnItem(giaoAn, ca.LopHoc.Ten),
            HocViens = hocViens.Select(h =>
            {
                daDiemDanh.TryGetValue(h.Id, out var dd);
                return new DiemDanhItemVM
                {
                    Id = h.Id,
                    HoTen = h.HoTen,
                    TrangThai = dd?.TrangThai ?? TrangThaiDiemDanh.CoMat,
                    MucDanhGia = dd?.MucDanhGia,
                    NhanXet = dd?.NhanXet
                };
            }).ToList()
        };
        return View(vm);
    }

    // View gửi lên: Ca.CaId và HocViens[i].Id / TrangThai / MucDanhGia / NhanXet
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuDiemDanh(DiemDanhPageVM vm)
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var caHocId = vm.Ca?.CaId ?? 0;
        var ca = await _db.CaHocs.FirstOrDefaultAsync(c => c.Id == caHocId);
        if (ca == null) return NotFound();
        if (ca.HlvId != hlv.Id && ca.TroGiangId != hlv.Id) return StatusCode(StatusCodes.Status403Forbidden);   // không điểm danh lớp khác

        var bayGio = DateTime.Now;
        if (!CaDangMoDiemDanh(ca, bayGio))
        {
            TempData["Loi"] = "Đã hết thời gian điểm danh của ca này (khóa sửa sau 24 giờ).";
            return RedirectToAction(nameof(DiemDanh), new { caHocId });
        }

        // Chỉ nhận học viên thật sự đang học lớp này, bỏ qua mọi Id lạ gửi lên
        var hopLe = await _db.DangKyLops
            .Where(d => d.LopHocId == ca.LopHocId && d.TrangThai == TrangThaiDangKy.DaKichHoat)
            .Select(d => d.HocVienId)
            .Distinct()
            .ToListAsync();

        var daCo = await _db.DiemDanhs.Where(d => d.CaHocId == caHocId).ToListAsync();
        var trangThaiHopLe = new[] { TrangThaiDiemDanh.CoMat, TrangThaiDiemDanh.VangCoPhep, TrangThaiDiemDanh.VangKhongPhep };

        foreach (var item in vm.HocViens ?? new List<DiemDanhItemVM>())
        {
            if (!hopLe.Contains(item.Id)) continue;

            var trangThai = trangThaiHopLe.Contains(item.TrangThai) ? item.TrangThai : TrangThaiDiemDanh.CoMat;
            var muc = item.MucDanhGia == MucDanhGia.Dat || item.MucDanhGia == MucDanhGia.CanCoGang ? item.MucDanhGia : null;
            var nhanXet = string.IsNullOrWhiteSpace(item.NhanXet) ? null : item.NhanXet.Trim();
            if (nhanXet != null && nhanXet.Length > 500) nhanXet = nhanXet.Substring(0, 500);

            var dd = daCo.FirstOrDefault(d => d.HocVienId == item.Id);
            if (dd == null)
            {
                _db.DiemDanhs.Add(new DiemDanhEntity
                {
                    CaHocId = caHocId,
                    HocVienId = item.Id,
                    TrangThai = trangThai,
                    MucDanhGia = muc,
                    NhanXet = nhanXet,
                    ThoiGianLuu = bayGio
                });
            }
            else
            {
                dd.TrangThai = trangThai;
                dd.MucDanhGia = muc;
                dd.NhanXet = nhanXet;
                dd.ThoiGianLuu = bayGio;
            }
        }
        await _db.SaveChangesAsync();

        await TinhLaiSoBuoiConLaiAsync(ca.LopHocId, hopLe);

        TempData["ThongBao"] = "Đã lưu điểm danh và nhận xét cho buổi tập.";
        return RedirectToAction(nameof(DiemDanh), new { caHocId });
    }

    // Số buổi còn lại = tổng số buổi - số buổi đã dùng (có mặt hoặc vắng không phép), tính từ dữ liệu điểm danh.
    private async Task TinhLaiSoBuoiConLaiAsync(int lopHocId, List<int> hocVienIds)
    {
        var hocPhis = await _db.HocPhis
            .Where(h => h.LopHocId == lopHocId
                        && h.TrangThai == TrangThaiHocPhi.DangHieuLuc
                        && hocVienIds.Contains(h.HocVienId))
            .ToListAsync();

        foreach (var hp in hocPhis)
        {
            var daDung = await _db.DiemDanhs.CountAsync(d =>
                d.HocVienId == hp.HocVienId
                && d.CaHoc.LopHocId == lopHocId
                && d.TrangThai != TrangThaiDiemDanh.VangCoPhep);
            hp.SoBuoiConLai = Math.Max(0, hp.TongSoBuoi - daDung);
        }
        await _db.SaveChangesAsync();
    }

    // ---------- Giáo án ----------
    private static GiaoAnItemVM ToGiaoAnItem(GiaoAnEntity g, string tenLop)
    {
        var gon = (g.NoiDung ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
        return new GiaoAnItemVM
        {
            Id = g.Id,
            TieuDe = g.TieuDe,
            NoiDung = g.NoiDung ?? "",
            Ngay = g.NgayTap.ToString("dd/MM/yyyy", Vi),
            TenLop = tenLop,
            TrichDoan = gon.Length > 120 ? gon.Substring(0, 120) + "…" : gon
        };
    }

    public async Task<IActionResult> GiaoAn()
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var homNay = DateTime.Today;
        var lopIds = await LopCuaHlv(hlv.Id).Select(l => l.Id).ToListAsync();

        var ds = await _db.GiaoAns
            .Include(g => g.LopHoc)
            .Where(g => lopIds.Contains(g.LopHocId))
            .ToListAsync();

        var vm = new GiaoAnListVM
        {
            SapToi = ds.Where(g => g.NgayTap >= homNay).OrderBy(g => g.NgayTap)
                       .Select(g => ToGiaoAnItem(g, g.LopHoc.Ten)).ToList(),
            DaQua = ds.Where(g => g.NgayTap < homNay).OrderByDescending(g => g.NgayTap).Take(20)
                      .Select(g => ToGiaoAnItem(g, g.LopHoc.Ten)).ToList()
        };
        return View(vm);
    }

    // id: sửa giáo án có sẵn; lopId + ngay (yyyy-MM-dd): soạn mới từ trang điểm danh
    public async Task<IActionResult> GiaoAnForm(int? id, int? lopId, string? ngay)
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var lopOptions = await LayLopOptionsAsync(hlv.Id);
        var vm = new GiaoAnFormVM { LopOptions = lopOptions };

        if (id.HasValue)
        {
            var g = await _db.GiaoAns.FirstOrDefaultAsync(x => x.Id == id.Value);
            if (g == null) return NotFound();
            if (!lopOptions.Any(l => l.Id == g.LopHocId)) return StatusCode(StatusCodes.Status403Forbidden);   // giáo án của lớp khác
            vm.Id = g.Id;
            vm.LopHocId = g.LopHocId;
            vm.NgayTap = g.NgayTap;
            vm.TieuDe = g.TieuDe;
            vm.NoiDung = g.NoiDung;
        }
        else
        {
            vm.LopHocId = lopId.HasValue && lopOptions.Any(l => l.Id == lopId.Value)
                ? lopId.Value
                : lopOptions.FirstOrDefault()?.Id ?? 0;
            if (DateTime.TryParseExact(ngay, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                vm.NgayTap = d;
        }
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuGiaoAn(GiaoAnFormVM vm)
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var lopOptions = await LayLopOptionsAsync(hlv.Id);
        vm.LopOptions = lopOptions;

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(vm.TieuDe) || string.IsNullOrWhiteSpace(vm.NoiDung))
        {
            if (ModelState.IsValid) ModelState.AddModelError("", "Vui lòng nhập tiêu đề và nội dung giáo án.");
            return View("GiaoAnForm", vm);
        }
        if (!lopOptions.Any(l => l.Id == vm.LopHocId)) return StatusCode(StatusCodes.Status403Forbidden);    // chỉ soạn giáo án cho lớp của mình

        var ngayChuan = vm.NgayTap.Date;
        var tieuDe = vm.TieuDe.Trim();
        var noiDung = vm.NoiDung.Trim();

        // Mỗi lớp chỉ có một giáo án mỗi ngày
        var trung = await _db.GiaoAns.FirstOrDefaultAsync(g =>
            g.LopHocId == vm.LopHocId && g.NgayTap == ngayChuan && g.Id != vm.Id);

        GiaoAnEntity? giaoAn = null;
        if (vm.Id > 0)
        {
            giaoAn = await _db.GiaoAns.FirstOrDefaultAsync(g => g.Id == vm.Id);
            if (giaoAn == null) return NotFound();
            if (!lopOptions.Any(l => l.Id == giaoAn.LopHocId)) return StatusCode(StatusCodes.Status403Forbidden);
            if (trung != null)
            {
                ModelState.AddModelError("", "Lớp này đã có giáo án cho ngày đó. Hãy sửa giáo án cũ hoặc chọn ngày khác.");
                return View("GiaoAnForm", vm);
            }
        }
        else
        {
            giaoAn = trung;   // nếu đã có giáo án cùng lớp, cùng ngày thì cập nhật thay vì tạo trùng
        }

        if (giaoAn == null)
        {
            _db.GiaoAns.Add(new GiaoAnEntity
            {
                LopHocId = vm.LopHocId,
                NgayTap = ngayChuan,
                TieuDe = tieuDe,
                NoiDung = noiDung,
                NgayCapNhat = DateTime.Now
            });
        }
        else
        {
            giaoAn.LopHocId = vm.LopHocId;
            giaoAn.NgayTap = ngayChuan;
            giaoAn.TieuDe = tieuDe;
            giaoAn.NoiDung = noiDung;
            giaoAn.NgayCapNhat = DateTime.Now;
        }

        await _db.SaveChangesAsync();
        TempData["ThongBao"] = $"Đã lưu giáo án ngày {ngayChuan.ToString("dd/MM/yyyy", Vi)}.";
        return RedirectToAction(nameof(GiaoAn));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaGiaoAn(int id)
    {
        var hlv = await LayHlvHienTaiAsync();
        if (hlv == null) return RedirectToAction("Logout", "DangNhap");

        var g = await _db.GiaoAns.FirstOrDefaultAsync(x => x.Id == id);
        if (g == null) return NotFound();

        var duocQuyen = await LopCuaHlv(hlv.Id).AnyAsync(l => l.Id == g.LopHocId);
        if (!duocQuyen) return StatusCode(StatusCodes.Status403Forbidden);

        _db.GiaoAns.Remove(g);
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã xóa giáo án.";
        return RedirectToAction(nameof(GiaoAn));
    }
}
