using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NguyenNgoKhanhDuy_DH52200571.Controllers;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using Xunit;

namespace BongRo.Tests;

public class NfrTests
{
    // ---------- NFR-02: phụ huynh không xem được dữ liệu học viên của phụ huynh khác ----------
    [Fact]
    public async Task TC_NFR02_01_PhuHuynhA_GoiHocVienIdCuaB_KhongThayDuLieuB()
    {
        using var db = H.NewDb();
        var hvA = H.HocVien(db, 12, true);
        var hvB = H.HocVien(db, 12, true);
        var nguoiDungA = db.PhuHuynhs.Find(hvA.PhuHuynhId)!.NguoiDungId;

        var s = new FakeSession();
        s.SetInt32("UserId", nguoiDungA);
        var c = H.Setup(new PhuHuynhController(db), s);

        var r = Assert.IsType<ViewResult>(await c.Index(hvB.Id));
        int? dangChon = ((dynamic)r.Model!).HocVienDangChonId;
        Assert.Null(dangChon);   // con của phụ huynh B không nằm trong danh sách của A: không trả dữ liệu nào
    }

    [Fact]
    public async Task TC_NFR02_02_KhongDangNhap_KhongCoHocVienNaoDuocChon()
    {
        using var db = H.NewDb();
        var hvB = H.HocVien(db, 12, true);
        var c = H.Setup(new PhuHuynhController(db));   // không có UserId trong phiên

        var r = Assert.IsType<ViewResult>(await c.Index(hvB.Id));
        int? dangChon = ((dynamic)r.Model!).HocVienDangChonId;
        Assert.Null(dangChon);
    }

    // ---------- NFR-05: form học thử giới hạn theo IP và kiểm tra đầu vào ----------
    static DangKyHocThuController HocThu(NguyenNgoKhanhDuy_DH52200571.Data.BongRoContext db, string ip)
    {
        var c = H.Setup(new DangKyHocThuController(db));
        c.ControllerContext.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse(ip);
        return c;
    }
    static DangKyHocThu Mau(string sdt = "0912345678") => new() { HoTen = "Nguyen Van A", SoDienThoai = sdt };

    [Fact]
    public async Task TC_NFR05_01_Gui4LanTuMotIp_LanThu4BiTuChoi()
    {
        using var db = H.NewDb();
        var c = HocThu(db, "10.0.0.1");
        for (int i = 0; i < 3; i++) await c.Gui(Mau());
        Assert.Equal(3, db.DangKyHocThus.Count());
        await c.Gui(Mau());
        Assert.Equal(3, db.DangKyHocThus.Count());
        Assert.NotNull(c.TempData["LoiDangKy"]);
    }

    [Fact]
    public async Task TC_NFR05_02_HaiIpKhacNhau_KhongAnhHuongNhau()
    {
        using var db = H.NewDb();
        var a = HocThu(db, "10.0.0.2");
        for (int i = 0; i < 3; i++) await a.Gui(Mau());
        var b = HocThu(db, "10.0.0.3");
        await b.Gui(Mau());
        Assert.Equal(4, db.DangKyHocThus.Count());
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("abcdefghij")]
    [InlineData("1912345678")]
    public async Task TC_NFR05_03_SoDienThoaiSai_BiTuChoi(string sdt)
    {
        using var db = H.NewDb();
        var c = HocThu(db, "10.0.0." + (10 + sdt.Length));
        await c.Gui(Mau(sdt));
        Assert.Empty(db.DangKyHocThus);
        Assert.NotNull(c.TempData["LoiDangKy"]);
    }
}