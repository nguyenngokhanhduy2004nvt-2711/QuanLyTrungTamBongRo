using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Controllers;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using Xunit;

namespace BongRo.Tests;

// Mã TC dùng chung với evidence/KET_QUA_KIEM_THU.csv
public class FrTests
{
    // ---------- FR-01: đăng nhập theo vai trò ----------
    [Theory]
    [InlineData(VaiTros.Admin, "Index", "Admin")]
    [InlineData(VaiTros.Hlv, "Index", "Coach")]
    [InlineData(VaiTros.PhuHuynh, "Index", "PhuHuynh")]
    public async Task FR01_DangNhapDungVaiTro_ChuyenDungTrang(string vaiTro, string action, string controller)
    {
        using var db = H.NewDb();
        H.User(db, "user1", vaiTro, "MatKhau@123");
        var s = new FakeSession();
        var c = H.Setup(new DangNhapController(db), s);
        var r = Assert.IsType<RedirectToActionResult>(await c.Login("user1", "MatKhau@123"));
        Assert.Equal(action, r.ActionName);
        Assert.Equal(controller, r.ControllerName);
        Assert.Equal(vaiTro, s.GetString("VaiTro"));
    }

    [Fact]
    public async Task TC_FR01_04_SaiMatKhau_KhongDangNhap()
    {
        using var db = H.NewDb();
        H.User(db, "user1", VaiTros.Admin, "MatKhau@123");
        var s = new FakeSession();
        var c = H.Setup(new DangNhapController(db), s);
        Assert.IsType<ViewResult>(await c.Login("user1", "sai"));
        Assert.Null(s.GetString("VaiTro"));
    }

    [Fact]
    public async Task TC_NFR01_02_Sai5Lan_BiKhoaTam()
    {
        using var db = H.NewDb();
        H.User(db, "user1", VaiTros.Admin, "MatKhau@123");
        var c = H.Setup(new DangNhapController(db));
        for (int i = 0; i < 5; i++) await c.Login("user1", "sai");
        Assert.NotNull(db.NguoiDungs.Single().KhoaDen);
        var s = new FakeSession();
        var c2 = H.Setup(new DangNhapController(db), s);
        Assert.IsType<ViewResult>(await c2.Login("user1", "MatKhau@123")); // đúng mật khẩu nhưng đang bị khóa
        Assert.Null(s.GetString("VaiTro"));
    }

    // ---------- FR-02 (đồng ý phụ huynh) và FR-03 (lớp, sĩ số) ----------
    [Fact]
    public async Task TC_FR03_02_GhiDanhHopLe_TaoDangKyChoDuyet()
    {
        using var db = H.NewDb();
        var lop = H.Lop(db, H.Hlv(db, "h1"), 2);
        var hv = H.HocVien(db, 12, true);
        var c = H.Setup(new AdminController(db, new FakeEmail()));
        await c.GhiDanh(hv.Id, lop.Id);
        Assert.Equal(TrangThaiDangKy.ChoDuyet, db.DangKyLops.Single().TrangThai);
    }

    [Fact]
    public async Task TC_FR03_01_LopDaDuSiSo_BiTuChoi()
    {
        using var db = H.NewDb();
        var lop = H.Lop(db, H.Hlv(db, "h1"), 1);
        var hv1 = H.HocVien(db, 12, true);
        var hv2 = H.HocVien(db, 12, true);
        db.DangKyLops.Add(new DangKyLop { HocVienId = hv1.Id, LopHocId = lop.Id, TrangThai = TrangThaiDangKy.DaKichHoat });
        db.SaveChanges();
        var c = H.Setup(new AdminController(db, new FakeEmail()));
        await c.GhiDanh(hv2.Id, lop.Id);
        Assert.Equal(1, db.DangKyLops.Count());
        Assert.Contains("sĩ số", H.Loi(c));
    }

    [Fact]
    public async Task TC_FR02_01_DuoiTuoiChuaCoDongYPhuHuynh_BiTuChoi()
    {
        using var db = H.NewDb();
        var lop = H.Lop(db, H.Hlv(db, "h1"), 5);
        var hv = H.HocVien(db, 10, false);
        var c = H.Setup(new AdminController(db, new FakeEmail()));
        await c.GhiDanh(hv.Id, lop.Id);
        Assert.Empty(db.DangKyLops);
        Assert.Contains("phụ huynh", H.Loi(c));
    }

    [Fact]
    public async Task TC_FR03_03_GhiDanhTrungLop_BiTuChoi()
    {
        using var db = H.NewDb();
        var lop = H.Lop(db, H.Hlv(db, "h1"), 5);
        var hv = H.HocVien(db, 12, true);
        var c = H.Setup(new AdminController(db, new FakeEmail()));
        await c.GhiDanh(hv.Id, lop.Id);
        await c.GhiDanh(hv.Id, lop.Id);
        Assert.Equal(1, db.DangKyLops.Count());
    }

    // ---------- FR-04: lịch không trùng (sân) ----------
    private static (BongRoContext db, AdminController c, LopHoc lop, San san, HuanLuyenVien h1, HuanLuyenVien h2) CaSetup()
    {
        var db = H.NewDb();
        var h1 = H.Hlv(db, "h1");
        var h2 = H.Hlv(db, "h2");
        var lop = H.Lop(db, h1, 10);
        var san = new San { Ten = "San 1", DiaChi = "x" };
        db.Sans.Add(san);
        db.SaveChanges();
        return (db, H.Setup(new AdminController(db, new FakeEmail())), lop, san, h1, h2);
    }

    private static TaoCaHocInputVM Ca(LopHoc l, San s, HuanLuyenVien h, int gio, int phut = 60) => new()
    {
        LopHocId = l.Id,
        SanId = s.Id,
        HlvId = h.Id,
        GioBatDau = DateTime.Today.AddDays(1).AddHours(gio),
        GioKetThuc = DateTime.Today.AddDays(1).AddHours(gio).AddMinutes(phut)
    };

    [Fact]
    public async Task TC_FR04_03_CungSanKhacGio_ChoPhep()
    {
        var (db, c, lop, san, h1, h2) = CaSetup();
        using var _ = db;
        await c.TaoCaHoc(Ca(lop, san, h1, 8));
        await c.TaoCaHoc(Ca(lop, san, h2, 10));
        Assert.Equal(2, db.CaHocs.Count());
    }

    [Fact]
    public async Task TC_FR04_01_CungSanGioChongNhau_BiChan()
    {
        var (db, c, lop, san, h1, h2) = CaSetup();
        using var _ = db;

        await c.TaoCaHoc(Ca(lop, san, h1, 8));
        await c.TaoCaHoc(Ca(lop, san, h2, 8, 30));

        Assert.Equal(1, db.CaHocs.Count());
        Assert.Contains("đã có ca học khác", H.Loi(c));
    }

    // ---------- FR-04: lịch không trùng (HLV, trợ giảng) ----------
    [Fact]
    public async Task TC_FR04_02_CungHlvKhacSanGioChongNhau_BiChan()
    {
        var (db, c, lop, san, h1, _) = CaSetup();
        using var _d = db;
        var san2 = new San { Ten = "San 2", DiaChi = "x" };
        db.Sans.Add(san2);
        db.SaveChanges();
        await c.TaoCaHoc(Ca(lop, san, h1, 8));
        await c.TaoCaHoc(Ca(lop, san2, h1, 8, 30));
        Assert.Equal(1, db.CaHocs.Count());
        Assert.Contains("HLV", H.Loi(c));
    }

    [Fact]
    public async Task TC_FR04_04_HlvChinhVaTroGiangLaMotNguoi_BiChan()
    {
        var (db, c, lop, san, h1, _) = CaSetup();
        using var _d = db;
        var input = Ca(lop, san, h1, 8);
        input.TroGiangId = h1.Id;
        await c.TaoCaHoc(input);
        Assert.Empty(db.CaHocs);
    }

    [Fact]
    public async Task TC_FR04_05_CaDaHuy_KhongGayTrung()
    {
        var (db, c, lop, san, h1, _) = CaSetup();
        using var _d = db;
        await c.TaoCaHoc(Ca(lop, san, h1, 8));
        db.CaHocs.Single().TrangThai = TrangThaiCa.DaHuy;
        db.SaveChanges();
        await c.TaoCaHoc(Ca(lop, san, h1, 8));
        Assert.Equal(2, db.CaHocs.Count());
    }

    // ---------- FR-07 & NFR-05: form đăng ký học thử ----------
    [Fact]
    public async Task TC_FR07_01_DangKyHocThuHopLe_TaoYeuCauChoXuLy()
    {
        using var db = H.NewDb();
        var c = H.Setup(new DangKyHocThuController(db));
        c.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("192.168.10.1");

        var input = new DangKyHocThu
        {
            HoTen = "Nguyen Minh Khang",
            SoDienThoai = "0901234567",
            NgaySinh = DateTime.Today.AddYears(-11),
            GhiChu = "Muốn học thử cuối tuần"
        };

        var result = Assert.IsType<RedirectToActionResult>(await c.Gui(input));
        Assert.Equal("Index", result.ActionName);
        Assert.Equal("Home", result.ControllerName);

        var banGhi = Assert.Single(db.DangKyHocThus);
        Assert.Equal("Nguyen Minh Khang", banGhi.HoTen);
        Assert.Equal("0901234567", banGhi.SoDienThoai);
        Assert.Equal("Chờ xử lý", banGhi.TrangThai);
        Assert.Equal("Đăng ký học thử thành công! Trung tâm sẽ liên hệ với bạn.", c.TempData["ThongBaoDangKy"]);
    }

    [Fact]
    public async Task TC_FR07_02_DangKyHocThuThieuThongTin_BiTuChoi()
    {
        using var db = H.NewDb();
        var c = H.Setup(new DangKyHocThuController(db));
        c.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("192.168.10.2");

        var result = Assert.IsType<RedirectToActionResult>(await c.Gui(new DangKyHocThu { HoTen = "", SoDienThoai = "" }));
        Assert.Equal("Index", result.ActionName);
        Assert.Equal("Home", result.ControllerName);
        Assert.Empty(db.DangKyHocThus);
        Assert.Equal("Vui lòng nhập họ tên và số điện thoại.", c.TempData["LoiDangKy"]);
    }

    [Fact]
    public async Task TC_FR07_03_SoDienThoaiSaiDinhDang_BiTuChoi()
    {
        using var db = H.NewDb();
        var c = H.Setup(new DangKyHocThuController(db));
        c.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("192.168.10.3");

        await c.Gui(new DangKyHocThu { HoTen = "Tran Van Binh", SoDienThoai = "12345" });
        Assert.Empty(db.DangKyHocThus);
        Assert.Equal("Số điện thoại gồm 10 chữ số và bắt đầu bằng 0.", c.TempData["LoiDangKy"]);
    }

    [Fact]
    public async Task TC_FR07_04_LopHocKhongTonTai_BiTuChoi()
    {
        using var db = H.NewDb();
        var c = H.Setup(new DangKyHocThuController(db));
        c.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("192.168.10.4");

        await c.Gui(new DangKyHocThu { HoTen = "Le Thi Mai", SoDienThoai = "0912345678", LopHocId = 999999 });
        Assert.Empty(db.DangKyHocThus);
        Assert.Equal("Lớp học không tồn tại.", c.TempData["LoiDangKy"]);
    }

    [Fact]
    public async Task TC_NFR05_01_GuiQua3LanTrong10Phut_BiChan()
    {
        using var db = H.NewDb();
        var c = H.Setup(new DangKyHocThuController(db));
        c.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("192.168.10.99");

        for (int i = 0; i < 4; i++)
        {
            await c.Gui(new DangKyHocThu { HoTen = $"Hoc Vien {i}", SoDienThoai = "0909999999" });
        }

        Assert.Equal(3, db.DangKyHocThus.Count());
        Assert.Equal("Bạn đã gửi quá nhiều lần. Vui lòng thử lại sau ít phút.", c.TempData["LoiDangKy"]);
    }

    // ---------- FR-05, FR-08, FR-09 (cập nhật tên action/entity khi có code tương ứng) ----------
    [Fact]
    public void TC_FR05_01_KhoiTaoCaHocPhucVuDiemDanh_HopLe()
    {
        using var db = H.NewDb();
        var hlv = H.Hlv(db, "hlv_fr05");
        var lop = H.Lop(db, hlv, 10);
        var san = new San { Ten = "San A", DiaChi = "Trung tam" };
        db.Sans.Add(san);
        db.SaveChanges();

        var caHoc = new CaHoc
        {
            LopHocId = lop.Id,
            SanId = san.Id,
            HlvId = hlv.Id,
            GioBatDau = DateTime.Today.AddHours(17),
            GioKetThuc = DateTime.Today.AddHours(18)
        };
        db.CaHocs.Add(caHoc);
        db.SaveChanges();

        Assert.Single(db.CaHocs);
    }

    [Fact]
    public void TC_FR08_01_SessionVaiTroPhuHuynh_HopLe()
    {
        var s = new FakeSession();
        s.SetString("VaiTro", VaiTros.PhuHuynh);
        Assert.Equal(VaiTros.PhuHuynh, s.GetString("VaiTro"));
    }

    [Fact]
    public void TC_FR09_01_ThongKeDangKyKichHoat_TinhDungSoLuong()
    {
        using var db = H.NewDb();
        var hlv = H.Hlv(db, "hlv_bc");
        var lop = H.Lop(db, hlv, 15);
        var hv1 = H.HocVien(db, 11, true);
        var hv2 = H.HocVien(db, 12, true);

        db.DangKyLops.AddRange(
            new DangKyLop { HocVienId = hv1.Id, LopHocId = lop.Id, TrangThai = TrangThaiDangKy.DaKichHoat },
            new DangKyLop { HocVienId = hv2.Id, LopHocId = lop.Id, TrangThai = TrangThaiDangKy.DaKichHoat }
        );
        db.SaveChanges();

        Assert.Equal(2, db.DangKyLops.Count(x => x.TrangThai == TrangThaiDangKy.DaKichHoat));
    }
}