using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers;

// Admin đăng thông báo: nghỉ học, giải đấu, thông báo chung (hiện ở trang chủ của HLV)
[VaiTro(VaiTros.Admin)]
public class AdminThongBaoController : Controller
{
    private readonly BongRoContext _db;
    public AdminThongBaoController(BongRoContext db) { _db = db; }

    private static string NhanLoai(string? loai) => loai switch
    {
        LoaiThongBao.NghiHoc => "Nghỉ học",
        LoaiThongBao.GiaiDau => "Giải đấu",
        _ => "Thông báo chung"
    };

    private async Task<ThongBaoAdminVM> TaoVm(ThongBaoFormVM form)
    {
        var lops = await _db.LopHocs.Where(l => l.TrangThai == TrangThaiLop.DangMo).OrderBy(l => l.Ten).ToListAsync();
        var items = await _db.ThongBaos.Include(t => t.LopHoc).OrderByDescending(t => t.NgayTao).Take(50).ToListAsync();
        return new ThongBaoAdminVM
        {
            Form = form,
            LopOptions = lops.Select(l => new LopOptionVM { Id = l.Id, Ten = l.Ten }).ToList(),
            Items = items.Select(t => new ThongBaoAdminItemVM
            {
                Id = t.Id,
                Loai = t.Loai,
                NhanLoai = NhanLoai(t.Loai),
                TieuDe = t.TieuDe,
                NoiDung = t.NoiDung,
                PhamVi = t.LopHoc == null ? "Toàn trung tâm" : t.LopHoc.Ten,
                NgaySuKien = t.NgaySuKien?.ToString("dd/MM/yyyy"),
                NgayDang = t.NgayTao.ToString("dd/MM/yyyy HH:mm")
            }).ToList()
        };
    }

    public async Task<IActionResult> Index() => View(await TaoVm(new ThongBaoFormVM()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ThongBaoFormVM form)
    {
        form.TieuDe = (form.TieuDe ?? "").Trim();
        form.NoiDung = (form.NoiDung ?? "").Trim();

        var loaiHopLe = new[] { LoaiThongBao.Chung, LoaiThongBao.NghiHoc, LoaiThongBao.GiaiDau };
        if (!loaiHopLe.Contains(form.Loai)) ModelState.AddModelError(nameof(form.Loai), "Loại thông báo không hợp lệ.");
        if (form.TieuDe.Length < 2 || form.TieuDe.Length > 200) ModelState.AddModelError(nameof(form.TieuDe), "Tiêu đề từ 2 đến 200 ký tự.");
        if (form.NoiDung.Length == 0 || form.NoiDung.Length > 1000) ModelState.AddModelError(nameof(form.NoiDung), "Nội dung từ 1 đến 1000 ký tự.");
        if (form.LopHocId.HasValue && !await _db.LopHocs.AnyAsync(l => l.Id == form.LopHocId.Value))
            ModelState.AddModelError(nameof(form.LopHocId), "Lớp không tồn tại.");

        if (!ModelState.IsValid) return View("Index", await TaoVm(form));

        _db.ThongBaos.Add(new ThongBao
        {
            Loai = form.Loai,
            TieuDe = form.TieuDe,
            NoiDung = form.NoiDung,
            LopHocId = form.LopHocId,
            NgaySuKien = form.NgaySuKien?.Date,
            NgayTao = DateTime.Now
        });
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = "Đã đăng thông báo.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        var t = await _db.ThongBaos.FindAsync(id);
        if (t == null) return NotFound();

        _db.ThongBaos.Remove(t);
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã xóa thông báo.";
        return RedirectToAction(nameof(Index));
    }
}
