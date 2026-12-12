using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;
using NguyenNgoKhanhDuy_DH52200571.Services;

namespace BongRo.Tests;

public class FakeSession : ISession
{
    private readonly Dictionary<string, byte[]> _d = new();
    public bool IsAvailable => true;
    public string Id => "test";
    public IEnumerable<string> Keys => _d.Keys;
    public void Clear() => _d.Clear();
    public Task CommitAsync(CancellationToken c = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken c = default) => Task.CompletedTask;
    public void Remove(string key) => _d.Remove(key);
    public void Set(string key, byte[] value) => _d[key] = value;
    public bool TryGetValue(string key, out byte[] value) => _d.TryGetValue(key, out value!);
}

public class FakeEmail : IEmailService
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

class NullTempData : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext c) => new Dictionary<string, object>();
    public void SaveTempData(HttpContext c, IDictionary<string, object> v) { }
}

public static class H
{
    public static BongRoContext NewDb() =>
        new(new DbContextOptionsBuilder<BongRoContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);

    public static T Setup<T>(T c, FakeSession? s = null) where T : Controller
    {
        var ctx = new DefaultHttpContext { Session = s ?? new FakeSession() };
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        c.TempData = new TempDataDictionary(ctx, new NullTempData());
        return c;
    }

    public static string? Loi(Controller c) => c.TempData["Loi"] as string;

    public static NguoiDung User(BongRoContext db, string ten, string vaiTro, string mk)
    {
        var u = new NguoiDung { TenDangNhap = ten, VaiTro = vaiTro, HoTen = ten };
        u.MatKhauHash = new Microsoft.AspNetCore.Identity.PasswordHasher<NguoiDung>().HashPassword(u, mk);
        db.NguoiDungs.Add(u); db.SaveChanges();
        return u;
    }

    public static HuanLuyenVien Hlv(BongRoContext db, string ten)
    {
        var u = User(db, ten, VaiTros.Hlv, "x");
        var h = new HuanLuyenVien { NguoiDungId = u.Id };
        db.HuanLuyenViens.Add(h); db.SaveChanges();
        return h;
    }

    public static LopHoc Lop(BongRoContext db, HuanLuyenVien h, int siSo)
    {
        var kh = new KhoaHoc { Ten = "KH", DonGia = 1000, TongSoBuoi = 10, HanSuDungNgay = 60 };
        db.KhoaHocs.Add(kh); db.SaveChanges();
        var l = new LopHoc { Ten = "Lop A", KhoaHocId = kh.Id, SiSoToiDa = siSo, HlvChinhId = h.Id, NgayKhaiGiang = DateTime.Today };
        db.LopHocs.Add(l); db.SaveChanges();
        return l;
    }

    public static HocVien HocVien(BongRoContext db, int tuoi, bool dongY)
    {
        var u = User(db, "ph" + Guid.NewGuid().ToString("N")[..6], VaiTros.PhuHuynh, "x");
        var ph = new PhuHuynh { NguoiDungId = u.Id };
        db.PhuHuynhs.Add(ph); db.SaveChanges();
        var hv = new HocVien { PhuHuynhId = ph.Id, HoTen = "HV", NgaySinh = DateTime.Today.AddYears(-tuoi).AddDays(-1),
                               NgayDongYPhuHuynh = dongY ? DateTime.Now : null };
        db.HocViens.Add(hv); db.SaveChanges();
        return hv;
    }
}
