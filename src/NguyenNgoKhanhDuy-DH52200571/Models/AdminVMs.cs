using System;
using System.Collections.Generic;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Models
{
    public class DoanhThuThangVM
    {
        public string NhanThang { get; set; } = "";
        public decimal DoanhThu { get; set; }
        public int PhanTramChieuCao { get; set; }
        public bool LaThangHienTai { get; set; }
    }

    public class HoatDongGanDayVM
    {
        public string TieuDe { get; set; } = "";
        public string MoTa { get; set; } = "";
        public string ThoiGianText { get; set; } = "";
        public string MauCham { get; set; } = ""; // "", "green", "blue"
    }

    public class AdminDashboardVM
    {
        public string TenAdmin { get; set; } = "Quản trị viên";
        public string NgayHienTaiText { get; set; } = "";

        public int TongHocVien { get; set; }
        public int TongHlv { get; set; }
        public int SoLopDangMo { get; set; }
        public int SoSanTap { get; set; }

        public int ChoDuyetDangKy { get; set; }
        public int ChoXacNhanHoaDon { get; set; }
        public int GopYChuaDoc { get; set; }
        public int BangLuongThangChuaNhap { get; set; }

        public List<DoanhThuThangVM> DoanhThu6Thang { get; set; } = new();
        public List<HoatDongGanDayVM> HoatDongGanDay { get; set; } = new();
    }

    public class AdminLopHocVM
    {
        public List<LopHoc> DanhSachLop { get; set; } = new();
        public List<DangKyLop> DangKyChoDuyet { get; set; } = new();
        public List<KhoaHoc> DanhSachKhoaHoc { get; set; } = new();
        public List<HuanLuyenVien> DanhSachHlv { get; set; } = new();
    }

    public class TaoLopInputVM
    {
        public string Ten { get; set; } = "";
        public int KhoaHocId { get; set; }
        public int SiSoToiDa { get; set; } = 20;
        public int HlvChinhId { get; set; }
        public int? HlvTroGiangId { get; set; }
        public DateTime NgayKhaiGiang { get; set; } = DateTime.Today;
    }

    public class AdminLichSanVM
    {
        public List<CaHoc> DanhSachCa { get; set; } = new();
        public List<San> DanhSachSan { get; set; } = new();
        public List<LopHoc> DanhSachLop { get; set; } = new();
        public List<HuanLuyenVien> DanhSachHlv { get; set; } = new();
    }

    public class TaoCaHocInputVM
    {
        public int LopHocId { get; set; }
        public int SanId { get; set; }
        public int HlvId { get; set; }
        public int? TroGiangId { get; set; }
        public DateTime GioBatDau { get; set; }
        public DateTime GioKetThuc { get; set; }
        public string Loai { get; set; } = LoaiCa.Thuong;
    }

    public class AdminHocPhiVM
    {
        public List<HoaDon> DanhSachHoaDon { get; set; } = new();
        public List<HocPhi> DanhSachHocPhi { get; set; } = new();
    }

    public class AdminBangLuongVM
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public List<BangLuong> DanhSachLuong { get; set; } = new();
    }

    public class AdminThongBaoVM
    {
        public List<ThongBao> DanhSachThongBao { get; set; } = new();
        public List<LopHoc> DanhSachLop { get; set; } = new();
    }
}