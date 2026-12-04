using System;
using System.Collections.Generic;

namespace NguyenNgoKhanhDuy_DH52200571.Models
{
    public class ConOptionVM
    {
        public int HocVienId { get; set; }
        public string HoTen { get; set; } = "";
    }

    public class NhanXetMoiVM
    {
        public string? MucDanhGia { get; set; }
        public string MucDanhGiaLabel { get; set; } = "";
        public string NhanXet { get; set; } = "";
        public string TenHlv { get; set; } = "Huấn luyện viên";
        public DateTime NgayBuoiTap { get; set; }
    }

     public class PhuHuynhThongBaoVM
    {
        public string Loai { get; set; } = "";
        public string TieuDe { get; set; } = "";
        public string NoiDung { get; set; } = "";
        public string PhamVi { get; set; } = "Toàn trung tâm";
        public DateTime? NgaySuKien { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class PhuHuynhHomeVM
    {
        public string TenPhuHuynh { get; set; } = "phụ huynh";
        public int? HocVienDangChonId { get; set; }
        public string TenHocVienDangChon { get; set; } = "";
        public List<ConOptionVM> DanhSachCon { get; set; } = new();

        public string TenLopSapToi { get; set; } = "Chưa có ca sắp tới";
        public string ThongTinCaSapToi { get; set; } = "";

        public int ChuyenCanPhanTram { get; set; }
        public string MoTaChuyenCan { get; set; } = "";

        public int SoBuoiConLai { get; set; }
        public string TrangThaiHocPhi { get; set; } = "";

        public string TenHlv { get; set; } = "Huấn luyện viên";
        public string TrangThaiDangKy { get; set; } = "Đang hoạt động";
        public int SoBuoiDaThamGia { get; set; }
        public int TongSoBuoi { get; set; }

        public NhanXetMoiVM? NhanXetMoiNhat { get; set; }
        public List<PhuHuynhThongBaoVM> ThongBaos { get; set; } = new();
    }

    public class LichHocItemVM
    {
        public string TenLop { get; set; } = "";
        public string TenSan { get; set; } = "";
        public string TenHlv { get; set; } = "Huấn luyện viên";
        public DateTime GioBatDau { get; set; }
        public DateTime GioKetThuc { get; set; }
        public string LoaiCa { get; set; } = "";
        public string TrangThaiCa { get; set; } = "";
        public string? LyDoHuy { get; set; }
        public string? LienKetBanDo { get; set; }
    }

    public class PhuHuynhLichHocVM
    {
        public int? HocVienDangChonId { get; set; }
        public string TenHocVienDangChon { get; set; } = "";
        public List<ConOptionVM> DanhSachCon { get; set; } = new();
        public List<LichHocItemVM> DanhSachCaHoc { get; set; } = new();
    }

    public class KetQuaBuoiTapVM
    {
        public DateTime NgayBuoiTap { get; set; }
        public string GioTap { get; set; } = "";
        public string TenLop { get; set; } = "";
        public string TenHlv { get; set; } = "Huấn luyện viên";
        public string TrangThaiDiemDanh { get; set; } = "";
        public string TrangThaiLabel { get; set; } = "";
        public string? MucDanhGia { get; set; }
        public string MucDanhGiaLabel { get; set; } = "";
        public string? NhanXet { get; set; }
    }

    public class PhuHuynhKetQuaVM
    {
        public int? HocVienDangChonId { get; set; }
        public string TenHocVienDangChon { get; set; } = "";
        public List<ConOptionVM> DanhSachCon { get; set; } = new();
        public int ChuyenCanPhanTram { get; set; }
        public int SoBuoiCoMat { get; set; }
        public int SoBuoiVangCoPhep { get; set; }
        public int SoBuoiVangKhongPhep { get; set; }
        public List<KetQuaBuoiTapVM> LichSu { get; set; } = new();
    }

    public class HocPhiChiTietVM
    {
        public int Id { get; set; }
        public string TenLop { get; set; } = "";
        public int TongSoBuoi { get; set; }
        public int SoBuoiConLai { get; set; }
        public DateTime? NgayKichHoat { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public string TrangThai { get; set; } = "";
        public string TrangThaiLabel { get; set; } = "";
        public string? MaHoaDon { get; set; }
        public decimal? SoTien { get; set; }
        public string? TrangThaiHoaDon { get; set; }
    }

    public class PhuHuynhHocPhiVM
    {
        public int? HocVienDangChonId { get; set; }
        public string TenHocVienDangChon { get; set; } = "";
        public List<ConOptionVM> DanhSachCon { get; set; } = new();
        public List<HocPhiChiTietVM> DanhSachHocPhi { get; set; } = new();
    }
}