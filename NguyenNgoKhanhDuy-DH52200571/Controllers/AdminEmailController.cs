using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using NguyenNgoKhanhDuy_DH52200571.Services;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers;

[VaiTro(VaiTros.Admin)]
public class AdminEmailController : Controller
{
    private readonly IEmailService _emailService;
    private readonly IWebHostEnvironment _environment;

    public AdminEmailController(IEmailService emailService, IWebHostEnvironment environment)
    {
        _emailService = emailService;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Index() => View(new EmailFormVM());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(EmailFormVM model)
    {
        model.EmailNhan = (model.EmailNhan ?? "").Trim();
        model.TieuDe = (model.TieuDe ?? "").Trim();
        model.NoiDung = (model.NoiDung ?? "").Trim();

        if (!MailAddress.TryCreate(model.EmailNhan, out _))
            ModelState.AddModelError(nameof(model.EmailNhan), "Địa chỉ email không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.TieuDe) || model.TieuDe.Length > 200)
            ModelState.AddModelError(nameof(model.TieuDe), "Tiêu đề bắt buộc và tối đa 200 ký tự.");
        if (string.IsNullOrWhiteSpace(model.NoiDung) || model.NoiDung.Length > 5000)
            ModelState.AddModelError(nameof(model.NoiDung), "Nội dung bắt buộc và tối đa 5000 ký tự.");

        if (!ModelState.IsValid)
            return View("Index", model);

        try
        {
            var noiDungHtml = System.Net.WebUtility.HtmlEncode(model.NoiDung)
                .Replace("\r\n", "<br>")
                .Replace("\n", "<br>");
            await _emailService.SendAsync(model.EmailNhan, model.TieuDe, $"<p>{noiDungHtml}</p>");
            TempData["ThongBao"] = $"Đã gửi email đến {model.EmailNhan}.";
        }
        catch (Exception ex)
        {
            TempData["Loi"] = "Không gửi được email. Kiểm tra cấu hình SMTP và thử lại.";
            if (_environment.IsDevelopment())
                TempData["LoiChiTiet"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
