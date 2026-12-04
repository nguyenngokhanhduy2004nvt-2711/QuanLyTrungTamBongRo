using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NguyenNgoKhanhDuy_DH52200571.Filters;

// NFR-03: chặn truy cập trái vai trò ở phía máy chủ. Dùng: [VaiTro(VaiTros.Admin)] trên Controller.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class VaiTroAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _vaiTros;
    public VaiTroAttribute(params string[] vaiTros) { _vaiTros = vaiTros; }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var vaiTro = context.HttpContext.Session.GetString("VaiTro");
        if (string.IsNullOrEmpty(vaiTro))
        {
            context.Result = new RedirectToActionResult("Login", "DangNhap", null);   // chưa đăng nhập
            return;
        }
        if (!_vaiTros.Contains(vaiTro))
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);     // sai vai trò
    }
}
