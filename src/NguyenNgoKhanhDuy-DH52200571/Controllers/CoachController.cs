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
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers;

[VaiTro(VaiTros.Hlv)]
public class CoachController : Controller
{
    private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
    private readonly BongRoContext _db;

    public CoachController(BongRoContext db)
    {
        _db = db;
    }

    private async Task<HuanLuyenVien?> LayHlvHienTaiAsync()
    {
        int? nguoiDungId = null;
        var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(claimId, out var parsedId))
            nguoiDungId = parsedId;
        else if (HttpContext.Session.GetInt32("UserId") is int sessionId)
            nguoiDungId = sessionId;

        if (nguoiDungId.HasValue)
        {
            return await _db.HuanLuyenViens
                .Include(h => h.NguoiDung)
                .FirstOrDefaultAsync(h => h.NguoiDungId == nguoiDungId.Value);
        }

        return await _db.HuanLuyenViens
            .Include(h => h.NguoiDung)
            .FirstOrDefaultAsync();
    }

    public async Task<IActionResult> Index()
    {
        var hlv = await LayHlvHienTaiAsync();
        ViewBag.TenHlv = hlv?.NguoiDung?.HoTen ?? HttpContext.Session.GetString("HoTen") ?? "Huấn luyện viên";

        if (hlv == null)
            return View(new List<CaHoc>());

        var caHocs = await _db.CaHocs
            .Include(c => c.LopHoc)
            .Include(c => c.San)
            .Include(c => c.DiemDanhs)
            .Where(c => c.HlvId == hlv.Id || c.TroGiangId == hlv.Id)
            .OrderByDescending(c => c.GioBatDau)
            .Take(30)
            .ToListAsync();

        return View(caHocs);
    }

    public async Task<IActionResult> DiemDanh(int caHocId)
    {
        var ca = await _db.CaHocs
            .Include(c => c.LopHoc)
            .Include(c => c.San)
            .Include(c => c.DiemDanhs)
            .FirstOrDefaultAsync(c => c.Id == caHocId);

        if (ca == null)
            return NotFound();

        var hocViens = await _db.DangKyLops
            .Include(d => d.HocVien)
            .Where(d => d.LopHocId == ca.LopHocId && d.TrangThai == TrangThaiDangKy.DaKichHoat)
            .Select(d => d.HocVien)
            .OrderBy(h => h.HoTen)
            .ToListAsync();

        ViewBag.CaHoc = ca;
        ViewBag.DiemDanhMap = ca.DiemDanhs.ToDictionary(d => d.HocVienId);
        return View(hocViens);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuDiemDanh(
        int caHocId,
        Dictionary<int, string> trangThaiMap,
        Dictionary<int, string?> mucDanhGiaMap,
        Dictionary<int, string?> nhanXetMap)
    {
        var ca = await _db.CaHocs.Include(c => c.DiemDanhs).FirstOrDefaultAsync(c => c.Id == caHocId);
        if (ca == null)
            return NotFound();

        var hocVienIds = await _db.DangKyLops
            .Where(d => d.LopHocId == ca.LopHocId && d.TrangThai == TrangThaiDangKy.DaKichHoat)
            .Select(d => d.HocVienId)
            .Distinct()
            .ToListAsync();

        foreach (var hvId in hocVienIds)
        {
            var trangThai = trangThaiMap != null && trangThaiMap.TryGetValue(hvId, out var tt) && !string.IsNullOrWhiteSpace(tt)
                ? tt
                : TrangThaiDiemDanh.CoMat;

            mucDanhGiaMap.TryGetValue(hvId, out var mucDanhGia);
            nhanXetMap.TryGetValue(hvId, out var nhanXet);

            var dd = ca.DiemDanhs.FirstOrDefault(d => d.HocVienId == hvId);
            if (dd == null)
            {
                _db.DiemDanhs.Add(new DiemDanh
                {
                    CaHocId = caHocId,
                    HocVienId = hvId,
                    TrangThai = trangThai,
                    MucDanhGia = string.IsNullOrWhiteSpace(mucDanhGia) ? null : mucDanhGia,
                    NhanXet = string.IsNullOrWhiteSpace(nhanXet) ? null : nhanXet.Trim(),
                    ThoiGianLuu = DateTime.Now
                });
            }
            else
            {
                dd.TrangThai = trangThai;
                dd.MucDanhGia = string.IsNullOrWhiteSpace(mucDanhGia) ? null : mucDanhGia;
                dd.NhanXet = string.IsNullOrWhiteSpace(nhanXet) ? null : nhanXet.Trim();
                dd.ThoiGianLuu = DateTime.Now;
            }
        }

        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã lưu điểm danh và nhận xét cho buổi tập.";
        return RedirectToAction(nameof(DiemDanh), new { caHocId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuGiaoAn(int lopHocId, DateTime ngayTap, string tieuDe, string noiDung)
    {
        if (string.IsNullOrWhiteSpace(tieuDe) || string.IsNullOrWhiteSpace(noiDung))
        {
            TempData["Loi"] = "Vui lòng nhập tiêu đề và nội dung giáo án.";
            return RedirectToAction(nameof(Index));
        }

        var ngayChuan = ngayTap.Date;
        var giaoAn = await _db.GiaoAns
            .FirstOrDefaultAsync(g => g.LopHocId == lopHocId && g.NgayTap == ngayChuan);

        if (giaoAn == null)
        {
            _db.GiaoAns.Add(new GiaoAn
            {
                LopHocId = lopHocId,
                NgayTap = ngayChuan,
                TieuDe = tieuDe.Trim(),
                NoiDung = noiDung.Trim(),
                NgayCapNhat = DateTime.Now
            });
        }
        else
        {
            giaoAn.TieuDe = tieuDe.Trim();
            giaoAn.NoiDung = noiDung.Trim();
            giaoAn.NgayCapNhat = DateTime.Now;
        }

        await _db.SaveChangesAsync();
        TempData["ThongBao"] = $"Đã lưu giáo án ngày {ngayChuan.ToString("dd/MM/yyyy", Vi)}.";
        return RedirectToAction(nameof(Index));
    }
}