using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Data;

// IF-07: dữ liệu giả lập (3 HLV, 5 lớp, 40 học viên, 2 sân). Chỉ nạp khi CSDL còn trống.
public static class DuLieuMau
{
    private record LichLop(string Ten, int Khoa, int Hlv, int? TroGiang, int San, DayOfWeek[] Thu, TimeSpan BatDau, TimeSpan KetThuc);

    public static void Nap(BongRoContext db)
    {
        if (db.NguoiDungs.Any()) return;

        var rnd = new Random(2026);
        var hasher = new PasswordHasher<NguoiDung>();
        var bayGio = DateTime.Now;
        var homNay = DateTime.Today;

        NguoiDung TaoTaiKhoan(string tenDangNhap, string vaiTro, string hoTen, string matKhau, string? sdt)
        {
            var u = new NguoiDung { TenDangNhap = tenDangNhap, VaiTro = vaiTro, HoTen = hoTen, SoDienThoai = sdt, DaDuyet = true, NgayTao = bayGio };
            u.MatKhauHash = hasher.HashPassword(u, matKhau);
            db.NguoiDungs.Add(u);
            return u;
        }
        T Chon<T>(T[] ds) => ds[rnd.Next(ds.Length)];

        // ----- Quản trị viên -----
        TaoTaiKhoan("admin", VaiTros.Admin, "Quản trị viên", "Admin@123", null);

        // ----- 3 huấn luyện viên -----
        var tenHlv = new[] { "Trần Văn Hùng", "Lê Thị Mai", "Nguyễn Quốc Bình" };
        var hlvs = new List<HuanLuyenVien>();
        NguoiDung? tkHlv1 = null;
        for (int i = 0; i < 3; i++)
        {
            var tk = TaoTaiKhoan($"hlv{i + 1}", VaiTros.Hlv, tenHlv[i], "Hlv@12345", $"09010000{i + 1:00}");
            if (i == 0) tkHlv1 = tk;
            var h = new HuanLuyenVien { NguoiDung = tk, ThuLaoCa = 200000, ThuLaoTroGiang = 120000 };
            db.HuanLuyenViens.Add(h);
            hlvs.Add(h);
        }

        // ----- 2 sân, 3 khóa học -----
        var sans = new[]
        {
            new San { Ten = "Sân A", DiaChi = "Địa chỉ mẫu 1 (dữ liệu giả lập)", LienKetBanDo = "https://maps.google.com/", DangMo = true },
            new San { Ten = "Sân B", DiaChi = "Địa chỉ mẫu 2 (dữ liệu giả lập)", LienKetBanDo = "https://maps.google.com/", DangMo = true }
        };
        db.Sans.AddRange(sans);

        var khoas = new[]
        {
            new KhoaHoc { Ten = "Cơ bản", DonGia = 1200000, TongSoBuoi = 12, HanSuDungNgay = 90, DangMo = true },
            new KhoaHoc { Ten = "Trung cấp", DonGia = 1800000, TongSoBuoi = 16, HanSuDungNgay = 120, DangMo = true },
            new KhoaHoc { Ten = "Nâng cao", DonGia = 2400000, TongSoBuoi = 24, HanSuDungNgay = 150, DangMo = true }
        };
        db.KhoaHocs.AddRange(khoas);

        // ----- 5 lớp, lịch cố định không trùng HLV/sân -----
        var t1730 = new TimeSpan(17, 30, 0);
        var t1900 = new TimeSpan(19, 0, 0);
        var lich = new[]
        {
            new LichLop("Cơ bản 1", 0, 0, null, 0, new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }, t1730, t1900),
            new LichLop("Cơ bản 2", 0, 1, null, 1, new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }, t1730, t1900),
            new LichLop("Trung cấp", 1, 0, null, 0, new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday }, t1730, t1900),
            new LichLop("Nâng cao", 2, 2, 1, 1, new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday }, t1730, t1900),
            new LichLop("Cuối tuần", 0, 1, null, 0, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }, new TimeSpan(8, 0, 0), new TimeSpan(9, 30, 0))
        };

        var lops = new List<LopHoc>();
        var casTheoLop = new List<List<CaHoc>>();
        for (int i = 0; i < lich.Length; i++)
        {
            var l = lich[i];
            var lop = new LopHoc
            {
                Ten = $"Lớp {l.Ten}",
                KhoaHoc = khoas[l.Khoa],
                SiSoToiDa = 12,
                HlvChinh = hlvs[l.Hlv],
                HlvTroGiang = l.TroGiang.HasValue ? hlvs[l.TroGiang.Value] : null,
                TrangThai = TrangThaiLop.DangMo,
                NgayKhaiGiang = homNay.AddDays(-60)
            };
            db.LopHocs.Add(lop);
            lops.Add(lop);

            var cas = new List<CaHoc>();
            for (var d = homNay.AddDays(-14); d <= homNay.AddDays(28); d = d.AddDays(1))
            {
                if (!l.Thu.Contains(d.DayOfWeek)) continue;
                var ca = new CaHoc
                {
                    LopHoc = lop,
                    San = sans[l.San],
                    Hlv = hlvs[l.Hlv],
                    TroGiang = l.TroGiang.HasValue ? hlvs[l.TroGiang.Value] : null,
                    GioBatDau = d + l.BatDau,
                    GioKetThuc = d + l.KetThuc,
                    Loai = LoaiCa.Thuong,
                    TrangThai = TrangThaiCa.DuKien
                };
                db.CaHocs.Add(ca);
                cas.Add(ca);
            }
            casTheoLop.Add(cas);
        }

        // ----- 20 phụ huynh, 40 học viên -----
        var ho = new[] { "Nguyễn", "Trần", "Lê", "Phạm", "Võ", "Đặng", "Bùi", "Hoàng" };
        var dem = new[] { "Minh", "Gia", "Quốc", "Thanh", "Ngọc", "Anh", "Bảo", "Khánh" };
        var ten = new[] { "An", "Hân", "Bảo", "Khang", "Vy", "Nam", "Linh", "Phúc", "Nhi", "Huy", "Trang", "Đạt", "Mai", "Long", "Thảo" };
        var hocViens = new List<HocVien>();
        NguoiDung? tkPh1 = null;
        for (int i = 1; i <= 20; i++)
        {
            var sdt = $"09020000{i:00}";
            var tk = TaoTaiKhoan($"ph{i:00}", VaiTros.PhuHuynh, $"Phụ huynh {ho[i % ho.Length]} {i:00}", "Ph@12345", sdt);
            if (i == 1) tkPh1 = tk;
            var ph = new PhuHuynh { NguoiDung = tk, LienHeKhanCap = sdt };
            db.PhuHuynhs.Add(ph);
            for (int k = 0; k < 2; k++)
            {
                var hv = new HocVien
                {
                    PhuHuynh = ph,
                    HoTen = $"{Chon(ho)} {Chon(dem)} {Chon(ten)}",
                    NgaySinh = homNay.AddYears(-rnd.Next(8, 16)).AddDays(-rnd.Next(0, 300)),
                    NgayDongYPhuHuynh = bayGio
                };
                db.HocViens.Add(hv);
                hocViens.Add(hv);
            }
        }

        // ----- Đăng ký lớp, học phí, hóa đơn -----
        // 35 học viên đang học, 2 chờ đóng học phí, 3 chờ Admin duyệt
        var hoatDongTheoLop = new List<List<(HocVien hv, HocPhi hp)>>();
        for (int i = 0; i < lops.Count; i++) hoatDongTheoLop.Add(new());
        int soHoaDon = 0;
        for (int idx = 0; idx < hocViens.Count; idx++)
        {
            var hv = hocViens[idx];
            var lop = lops[idx % lops.Count];
            var khoa = lop.KhoaHoc;

            if (idx < 35)
            {
                var ngayDong = homNay.AddDays(-rnd.Next(15, 46));
                var hp = new HocPhi
                {
                    HocVien = hv,
                    LopHoc = lop,
                    TongSoBuoi = khoa.TongSoBuoi,
                    SoBuoiConLai = khoa.TongSoBuoi,
                    NgayKichHoat = ngayDong,
                    NgayHetHan = ngayDong.AddDays(khoa.HanSuDungNgay),
                    TrangThai = TrangThaiHocPhi.DangHieuLuc
                };
                db.HocPhis.Add(hp);
                db.DangKyLops.Add(new DangKyLop { HocVien = hv, LopHoc = lop, TrangThai = TrangThaiDangKy.DaKichHoat, NgayGui = ngayDong.AddDays(-3), NgayDuyet = ngayDong.AddDays(-2) });
                db.HoaDons.Add(new HoaDon { HocPhi = hp, MaHoaDon = $"HD{++soHoaDon:0000}", SoTien = khoa.DonGia, NgayDong = ngayDong, HinhThuc = idx % 2 == 0 ? "Chuyển khoản" : "Tiền mặt", TrangThai = TrangThaiHoaDon.DaThanhToan });
                hoatDongTheoLop[idx % lops.Count].Add((hv, hp));
            }
            else if (idx < 37)
            {
                var hp = new HocPhi { HocVien = hv, LopHoc = lop, TongSoBuoi = khoa.TongSoBuoi, SoBuoiConLai = khoa.TongSoBuoi, TrangThai = TrangThaiHocPhi.ChoThanhToan };
                db.HocPhis.Add(hp);
                db.DangKyLops.Add(new DangKyLop { HocVien = hv, LopHoc = lop, TrangThai = TrangThaiDangKy.ChoHocPhi, NgayGui = homNay.AddDays(-4), NgayDuyet = homNay.AddDays(-3) });
                db.HoaDons.Add(new HoaDon { HocPhi = hp, MaHoaDon = $"HD{++soHoaDon:0000}", SoTien = khoa.DonGia, TrangThai = TrangThaiHoaDon.ChoXacNhan });
            }
            else
            {
                db.DangKyLops.Add(new DangKyLop { HocVien = hv, LopHoc = lop, TrangThai = TrangThaiDangKy.ChoDuyet, NgayGui = homNay.AddDays(-rnd.Next(0, 3)) });
            }
        }

        // ----- Điểm danh cho các ca đã diễn ra -----
        var nhanXets = new[]
        {
            "Em tập trung tốt, cần luyện thêm kỹ thuật dẫn bóng.",
            "Ném rổ tiến bộ rõ rệt.",
            "Cần chú ý phối hợp với đồng đội.",
            "Thể lực tốt, cố gắng phát huy."
        };
        var daDung = new Dictionary<HocPhi, int>();
        for (int i = 0; i < lops.Count; i++)
        {
            foreach (var ca in casTheoLop[i].Where(c => c.GioKetThuc < bayGio))
            {
                foreach (var (hv, hp) in hoatDongTheoLop[i])
                {
                    var r = rnd.NextDouble();
                    var trangThai = r < 0.88 ? TrangThaiDiemDanh.CoMat : r < 0.94 ? TrangThaiDiemDanh.VangCoPhep : TrangThaiDiemDanh.VangKhongPhep;
                    var dd = new DiemDanh { CaHoc = ca, HocVien = hv, TrangThai = trangThai, ThoiGianLuu = ca.GioKetThuc };
                    if (trangThai == TrangThaiDiemDanh.CoMat && rnd.NextDouble() < 0.3)
                    {
                        dd.NhanXet = Chon(nhanXets);
                        dd.MucDanhGia = rnd.NextDouble() < 0.85 ? MucDanhGia.Dat : MucDanhGia.CanCoGang;
                    }
                    db.DiemDanhs.Add(dd);
                    if (trangThai != TrangThaiDiemDanh.VangCoPhep)   // vắng có phép không trừ buổi
                    {
                        daDung.TryGetValue(hp, out var n);
                        daDung[hp] = n + 1;
                    }
                }
            }
        }

        // Số buổi còn lại = tổng số buổi - số buổi đã dùng. Vài học viên cố ý "sắp hết hạn" để thử cảnh báo.
        int dem2 = 0;
        foreach (var lopHoatDong in hoatDongTheoLop)
        {
            foreach (var (_, hp) in lopHoatDong)
            {
                daDung.TryGetValue(hp, out var used);
                hp.SoBuoiConLai = Math.Max(0, hp.TongSoBuoi - used);
                if (dem2 < 3) { hp.TongSoBuoi = used + 2; hp.SoBuoiConLai = 2; }          // còn 2 buổi
                else if (dem2 < 5) hp.NgayHetHan = homNay.AddDays(5);                      // còn 5 ngày
                dem2++;
            }
        }

        // ----- Thông báo, giáo án và góp ý mẫu -----
        db.ThongBaos.Add(new ThongBao { Loai = LoaiThongBao.Chung, TieuDe = "Chào mừng đến với trung tâm", NoiDung = "Thông báo mẫu cho toàn trung tâm.", NgayTao = bayGio.AddDays(-7) });
        db.ThongBaos.Add(new ThongBao { Loai = LoaiThongBao.NghiHoc, TieuDe = "Thông báo mẫu: nghỉ học", NoiDung = "Nội dung mẫu về lịch nghỉ học, quản trị viên có thể sửa hoặc đăng thông báo mới.", NgaySuKien = homNay.AddDays(3), NgayTao = bayGio.AddDays(-1) });
        db.ThongBaos.Add(new ThongBao { Loai = LoaiThongBao.GiaiDau, TieuDe = "Thông báo mẫu: giải đấu cho học viên", NoiDung = "Nội dung mẫu về giải đấu, quản trị viên có thể sửa hoặc đăng thông báo mới.", NgaySuKien = homNay.AddDays(10), NgayTao = bayGio.AddHours(-5) });
        db.ThongBaos.Add(new ThongBao { Loai = LoaiThongBao.Chung, TieuDe = "Thông báo lớp", NoiDung = "Thông báo mẫu cho lớp Cơ bản 1.", LopHoc = lops[0], NgayTao = bayGio.AddDays(-2) });

        const string noiDungGiaoAn = "1. Khởi động 10 phút: chạy nhẹ quanh sân, giãn cơ.\n2. Kỹ thuật: dẫn bóng hai tay, chuyền bóng ngực.\n3. Bài tập: chuyền bóng theo cặp 15 phút.\n4. Trận tập nhỏ 20 phút.\n5. Thả lỏng 5 phút.";
        for (int i = 0; i < lops.Count; i++)
        {
            foreach (var ca in casTheoLop[i].Where(c => c.GioBatDau.Date >= homNay.AddDays(-1)).Take(4))
            {
                db.GiaoAns.Add(new GiaoAn { LopHoc = lops[i], NgayTap = ca.GioBatDau.Date, TieuDe = "Giáo án mẫu", NoiDung = noiDungGiaoAn, NgayCapNhat = bayGio });
            }
        }
        db.GopYs.Add(new GopY { NguoiGui = tkPh1!, NoiDung = "Góp ý mẫu từ phụ huynh.", TrangThai = TrangThaiGopY.ChuaDoc, NgayGui = bayGio.AddDays(-1) });
        db.GopYs.Add(new GopY { NguoiGui = tkHlv1!, NoiDung = "Góp ý mẫu từ huấn luyện viên.", TrangThai = TrangThaiGopY.ChuaDoc, NgayGui = bayGio.AddDays(-1) });

        db.SaveChanges();
    }
}