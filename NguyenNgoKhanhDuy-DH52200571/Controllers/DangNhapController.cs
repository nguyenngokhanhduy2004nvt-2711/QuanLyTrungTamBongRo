using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers;

public class DangNhapController : Controller
{
    private const int SoLanSaiToiDa = 5;   // NFR-04: sai quá số lần này thì khóa tạm
    private const int PhutKhoa = 5;

    private readonly BongRoContext _db;
    private readonly PasswordHasher<NguoiDung> _hasher = new();

    public DangNhapController(BongRoContext db) { _db = db; }

    // ---------- FR-02: đăng nhập ----------
    [HttpGet]
    public IActionResult Login()
    {
        var vaiTro = HttpContext.Session.GetString("VaiTro");
        if (!string.IsNullOrEmpty(vaiTro)) return ChuyenTheoVaiTro(vaiTro);
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
    {
        tenDangNhap = (tenDangNhap ?? "").Trim();
        matKhau ??= "";
        const string saiThongTin = "Sai tên đăng nhập hoặc mật khẩu.";

        if (tenDangNhap.Length == 0 || matKhau.Length == 0)
        {
            ViewBag.Error = "Vui lòng nhập tên đăng nhập và mật khẩu.";
            return View();
        }

        var user = await _db.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);
        if (user == null) { ViewBag.Error = saiThongTin; return View(); }

        if (user.BiKhoa) { ViewBag.Error = "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên."; return View(); }

        if (user.KhoaDen.HasValue && user.KhoaDen.Value > DateTime.Now)
        {
            var phut = (int)Math.Ceiling((user.KhoaDen.Value - DateTime.Now).TotalMinutes);
            ViewBag.Error = $"Đăng nhập sai quá nhiều lần. Vui lòng thử lại sau {phut} phút.";
            return View();
        }

        if (!user.DaDuyet) { ViewBag.Error = "Tài khoản đang chờ quản trị viên duyệt."; return View(); }

        var ketQua = _hasher.VerifyHashedPassword(user, user.MatKhauHash, matKhau);
        if (ketQua == PasswordVerificationResult.Failed)
        {
            user.SoLanSaiMatKhau++;
            if (user.SoLanSaiMatKhau >= SoLanSaiToiDa)
            {
                user.KhoaDen = DateTime.Now.AddMinutes(PhutKhoa);
                user.SoLanSaiMatKhau = 0;
            }
            await _db.SaveChangesAsync();
            ViewBag.Error = saiThongTin;
            return View();
        }

        if (ketQua == PasswordVerificationResult.SuccessRehashNeeded)
            user.MatKhauHash = _hasher.HashPassword(user, matKhau);
        user.SoLanSaiMatKhau = 0;
        user.KhoaDen = null;
        await _db.SaveChangesAsync();

        HttpContext.Session.Clear();   // phiên mới sau đăng nhập
        HttpContext.Session.SetInt32("UserId", user.Id);   // phải là SetInt32 vì các controller đọc bằng GetInt32
        HttpContext.Session.SetString("VaiTro", user.VaiTro);
        HttpContext.Session.SetString("HoTen", user.HoTen);
        return ChuyenTheoVaiTro(user.VaiTro);
    }

    // ---------- FR-01: phụ huynh tự đăng ký, chờ Admin duyệt ----------
    [HttpGet]
    public IActionResult DangKy() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangKy(string hoTen, string email, string soDienThoai, string tenDangNhap, string matKhau, string nhapLaiMatKhau)
    {
        hoTen = (hoTen ?? "").Trim();
        email = (email ?? "").Trim();
        soDienThoai = (soDienThoai ?? "").Trim();
        tenDangNhap = (tenDangNhap ?? "").Trim();
        matKhau ??= "";
        nhapLaiMatKhau ??= "";

        string? loi = null;
        if (hoTen.Length < 2 || hoTen.Length > 100) loi = "Họ tên phải từ 2 đến 100 ký tự.";
        else if (!Regex.IsMatch(soDienThoai, @"^0\d{9}$")) loi = "Số điện thoại gồm 10 chữ số và bắt đầu bằng 0.";
        else if (!new EmailAddressAttribute().IsValid(email)) loi = "Email không hợp lệ.";
        else if (!Regex.IsMatch(tenDangNhap, @"^[a-zA-Z0-9._]{4,50}$")) loi = "Tên đăng nhập gồm 4 đến 50 ký tự: chữ không dấu, số, dấu chấm hoặc gạch dưới.";
        else if (matKhau.Length < 8 || !matKhau.Any(char.IsLetter) || !matKhau.Any(char.IsDigit)) loi = "Mật khẩu tối thiểu 8 ký tự, gồm cả chữ và số.";
        else if (matKhau != nhapLaiMatKhau) loi = "Mật khẩu nhập lại không khớp.";
        else if (await _db.NguoiDungs.AnyAsync(u => u.TenDangNhap == tenDangNhap)) loi = "Tên đăng nhập đã được sử dụng.";

        if (loi != null)
        {
            ViewBag.Error = loi;
            ViewBag.HoTen = hoTen; ViewBag.Email = email; ViewBag.SoDienThoai = soDienThoai; ViewBag.TenDangNhap = tenDangNhap;
            return View();
        }

        var user = new NguoiDung { TenDangNhap = tenDangNhap, VaiTro = VaiTros.PhuHuynh, HoTen = hoTen, Email = email, SoDienThoai = soDienThoai, DaDuyet = false };
        user.MatKhauHash = _hasher.HashPassword(user, matKhau);
        _db.NguoiDungs.Add(user);
        _db.PhuHuynhs.Add(new PhuHuynh { NguoiDung = user, LienHeKhanCap = soDienThoai });
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = "Đăng ký thành công. Vui lòng chờ quản trị viên duyệt tài khoản.";
        return RedirectToAction("Login");
    }

    // ---------- Đăng xuất ----------
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private IActionResult ChuyenTheoVaiTro(string vaiTro) => vaiTro switch
    {
        VaiTros.Admin => RedirectToAction("Index", "Admin"),
        VaiTros.Hlv => RedirectToAction("Index", "Coach"),
        _ => RedirectToAction("Index", "PhuHuynh")
    };
}
