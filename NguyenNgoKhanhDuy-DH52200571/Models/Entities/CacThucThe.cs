using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace NguyenNgoKhanhDuy_DH52200571.Models.Entities;

// ---------- Hằng số trạng thái (lưu chữ dễ đọc trong CSDL) ----------
public static class VaiTros { public const string Admin = "Admin"; public const string Hlv = "HLV"; public const string PhuHuynh = "PhuHuynh"; }
public static class TrangThaiLop { public const string DangMo = "DangMo"; public const string DaBeMac = "DaBeMac"; }
public static class TrangThaiDangKy { public const string ChoDuyet = "ChoDuyet"; public const string ChoHocPhi = "ChoHocPhi"; public const string DaKichHoat = "DaKichHoat"; public const string TuChoi = "TuChoi"; }
public static class TrangThaiCa { public const string DuKien = "DuKien"; public const string DaHuy = "DaHuy"; }
public static class LoaiCa { public const string Thuong = "Thuong"; public const string Bu = "Bu"; public const string DayThay = "DayThay"; }
public static class TrangThaiDiemDanh { public const string CoMat = "CoMat"; public const string VangCoPhep = "VangCoPhep"; public const string VangKhongPhep = "VangKhongPhep"; }
public static class MucDanhGia { public const string Dat = "Dat"; public const string CanCoGang = "CanCoGang"; }
public static class TrangThaiHocPhi { public const string ChoThanhToan = "ChoThanhToan"; public const string DangHieuLuc = "DangHieuLuc"; public const string HetHan = "HetHan"; }
public static class TrangThaiHoaDon { public const string ChoXacNhan = "ChoXacNhan"; public const string DaThanhToan = "DaThanhToan"; }
public static class TrangThaiLuong { public const string Nhap = "Nhap"; public const string ChoDoiSoat = "ChoDoiSoat"; public const string DaThanhToan = "DaThanhToan"; }
public static class TrangThaiGopY { public const string ChuaDoc = "ChuaDoc"; public const string DangXuLy = "DangXuLy"; public const string DaGiaiQuyet = "DaGiaiQuyet"; }

public static class LoaiThongBao { public const string Chung = "Chung"; public const string NghiHoc = "NghiHoc"; public const string GiaiDau = "GiaiDau"; }

// ---------- DR-01: Người dùng ----------
public class NguoiDung
{
    public int Id { get; set; }
    [Required, MaxLength(50)] public string TenDangNhap { get; set; } = "";
    [Required] public string MatKhauHash { get; set; } = "";          // băm một chiều, không lưu mật khẩu gốc
    [Required, MaxLength(20)] public string VaiTro { get; set; } = "";
    [Required, MaxLength(100)] public string HoTen { get; set; } = "";
    [EmailAddress, MaxLength(150)] public string? Email { get; set; }
    [MaxLength(20)] public string? SoDienThoai { get; set; }
    [MaxLength(300)] public string? AnhDaiDien { get; set; }
    public bool DaDuyet { get; set; } = true;                          // phụ huynh tự đăng ký thì chờ Admin duyệt
    public bool BiKhoa { get; set; }
    public int SoLanSaiMatKhau { get; set; }
    public DateTime? KhoaDen { get; set; }                             // khóa tạm khi đăng nhập sai nhiều lần
    public DateTime NgayTao { get; set; } = DateTime.Now;
}

// ---------- DR-03: Huấn luyện viên ----------
public class HuanLuyenVien
{
    public int Id { get; set; }
    public int NguoiDungId { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public decimal ThuLaoCa { get; set; }                              // thù lao mỗi ca khi là HLV chính
    public decimal ThuLaoTroGiang { get; set; }                        // thù lao mỗi ca khi là trợ giảng
    [MaxLength(50)] public string? TaiKhoanNganHang { get; set; }
}

// ---------- DR-02: Phụ huynh, Học viên ----------
public class PhuHuynh
{
    public int Id { get; set; }
    public int NguoiDungId { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    [MaxLength(20)] public string? LienHeKhanCap { get; set; }
    public ICollection<HocVien> HocViens { get; set; } = new List<HocVien>();
}

public class HocVien
{
    public int Id { get; set; }
    public int PhuHuynhId { get; set; }
    public PhuHuynh PhuHuynh { get; set; } = null!;
    [Required, MaxLength(100)] public string HoTen { get; set; } = "";
    public DateTime NgaySinh { get; set; }
    [MaxLength(20)] public string? SoDienThoai { get; set; }
    [MaxLength(300)] public string? AnhDaiDien { get; set; }

    // FR-02: Thời điểm phụ huynh xác nhận đồng ý
    public DateTime? NgayDongYPhuHuynh { get; set; }
}
// ---------- DR-04: Khóa học, Sân ----------
public class KhoaHoc
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Ten { get; set; } = "";
    public decimal DonGia { get; set; }
    public int TongSoBuoi { get; set; }
    public int HanSuDungNgay { get; set; }                             // thời hạn của gói, tính từ ngày kích hoạt
    public bool DangMo { get; set; } = true;
}

public class San
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Ten { get; set; } = "";
    [MaxLength(300)] public string DiaChi { get; set; } = "";
    [MaxLength(500)] public string? LienKetBanDo { get; set; }         // liên kết Google Maps
    public bool DangMo { get; set; } = true;
}

// ---------- DR-05: Lớp, Đăng ký lớp ----------
public class LopHoc
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Ten { get; set; } = "";
    public int KhoaHocId { get; set; }
    public KhoaHoc KhoaHoc { get; set; } = null!;
    public int SiSoToiDa { get; set; }
    public int HlvChinhId { get; set; }
    public HuanLuyenVien HlvChinh { get; set; } = null!;
    public int? HlvTroGiangId { get; set; }
    public HuanLuyenVien? HlvTroGiang { get; set; }
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiLop.DangMo;
    public DateTime NgayKhaiGiang { get; set; }
}

public class DangKyLop
{
    public int Id { get; set; }
    public int HocVienId { get; set; }
    public HocVien HocVien { get; set; } = null!;
    public int LopHocId { get; set; }
    public LopHoc LopHoc { get; set; } = null!;
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiDangKy.ChoDuyet;
    public DateTime NgayGui { get; set; } = DateTime.Now;
    public DateTime? NgayDuyet { get; set; }
}

// ---------- DR-06: Ca học ----------
public class CaHoc
{
    public int Id { get; set; }
    public int LopHocId { get; set; }
    public LopHoc LopHoc { get; set; } = null!;
    public int SanId { get; set; }
    public San San { get; set; } = null!;
    public int HlvId { get; set; }                                     // HLV thực tế dạy ca này
    public HuanLuyenVien Hlv { get; set; } = null!;
    public int? TroGiangId { get; set; }
    public HuanLuyenVien? TroGiang { get; set; }
    public int? HlvGocId { get; set; }                                 // HLV ban đầu, chỉ có khi dạy thay
    public HuanLuyenVien? HlvGoc { get; set; }
    public DateTime GioBatDau { get; set; }
    public DateTime GioKetThuc { get; set; }
    [MaxLength(20)] public string Loai { get; set; } = LoaiCa.Thuong;
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiCa.DuKien;
    [MaxLength(300)] public string? LyDoHuy { get; set; }
    public ICollection<DiemDanh> DiemDanhs { get; set; } = new List<DiemDanh>();
}

// ---------- DR-07: Điểm danh ----------
public class DiemDanh
{
    public int Id { get; set; }
    public int CaHocId { get; set; }
    public CaHoc CaHoc { get; set; } = null!;
    public int HocVienId { get; set; }
    public HocVien HocVien { get; set; } = null!;
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiDiemDanh.CoMat;
    [MaxLength(500)] public string? NhanXet { get; set; }
    [MaxLength(20)] public string? MucDanhGia { get; set; }
    public DateTime ThoiGianLuu { get; set; } = DateTime.Now;          // khóa sửa sau 24 giờ kể từ khi ca kết thúc
}

// ---------- DR-08: Học phí, Hóa đơn ----------
public class HocPhi
{
    public int Id { get; set; }
    public int HocVienId { get; set; }
    public HocVien HocVien { get; set; } = null!;
    public int LopHocId { get; set; }
    public LopHoc LopHoc { get; set; } = null!;
    public int TongSoBuoi { get; set; }
    public int SoBuoiConLai { get; set; }
    public DateTime? NgayKichHoat { get; set; }
    public DateTime? NgayHetHan { get; set; }
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiHocPhi.ChoThanhToan;
}

public class HoaDon
{
    public int Id { get; set; }
    public int HocPhiId { get; set; }
    public HocPhi HocPhi { get; set; } = null!;
    [Required, MaxLength(20)] public string MaHoaDon { get; set; } = "";
    public decimal SoTien { get; set; }
    public DateTime? NgayDong { get; set; }
    [MaxLength(30)] public string? HinhThuc { get; set; }
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiHoaDon.ChoXacNhan;
}

// ---------- DR-09: Bảng lương ----------
public class BangLuong
{
    public int Id { get; set; }
    public int HlvId { get; set; }
    public HuanLuyenVien Hlv { get; set; } = null!;
    public int Thang { get; set; }
    public int Nam { get; set; }
    public int SoCa { get; set; }
    public decimal TongThuLao { get; set; }
    public decimal Thuong { get; set; }
    public decimal Phat { get; set; }
    public decimal ThucNhan { get; set; }
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiLuong.Nhap;
}

// ---------- DR-10: Giáo án, Thông báo, Góp ý ----------
public class GiaoAn
{
    public int Id { get; set; }
    public int LopHocId { get; set; }
    public LopHoc LopHoc { get; set; } = null!;
    public DateTime NgayTap { get; set; }                              // ngày tập (chỉ lấy phần ngày), mỗi lớp một giáo án mỗi ngày
    [Required, MaxLength(200)] public string TieuDe { get; set; } = "";
    [Required, MaxLength(4000)] public string NoiDung { get; set; } = "";
    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
}

public class ThongBao
{
    public int Id { get; set; }
    [MaxLength(20)] public string Loai { get; set; } = LoaiThongBao.Chung;   // Chung, NghiHoc, GiaiDau
    [Required, MaxLength(200)] public string TieuDe { get; set; } = "";
    [Required, MaxLength(1000)] public string NoiDung { get; set; } = "";
    public int? LopHocId { get; set; }                                 // null = thông báo cho toàn trung tâm
    public LopHoc? LopHoc { get; set; }
    public DateTime? NgaySuKien { get; set; }                          // ngày nghỉ học, ngày thi đấu...
    public DateTime NgayTao { get; set; } = DateTime.Now;
}

public class GopY
{
    public int Id { get; set; }
    public int NguoiGuiId { get; set; }
    public NguoiDung NguoiGui { get; set; } = null!;
    [Required, MaxLength(1000)] public string NoiDung { get; set; } = "";
    [MaxLength(20)] public string TrangThai { get; set; } = TrangThaiGopY.ChuaDoc;
    public DateTime NgayGui { get; set; } = DateTime.Now;
}

// ---------- DR-11: Nhật ký thay đổi học phí và lương ----------
public class NhatKy
{
    public int Id { get; set; }
    public int NguoiThaoTacId { get; set; }
    public NguoiDung NguoiThaoTac { get; set; } = null!;
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    [Required, MaxLength(20)] public string DoiTuong { get; set; } = "";   // "HocPhi" hoặc "Luong"
    public int DoiTuongId { get; set; }
    [MaxLength(500)] public string? GiaTriCu { get; set; }
    [MaxLength(500)] public string? GiaTriMoi { get; set; }
}

public class DangKyHocThu
{
    public int Id { get; set; }

    public string HoTen { get; set; } = "";

    public string SoDienThoai { get; set; } = "";

    public DateTime? NgaySinh { get; set; }

    public int? LopHocId { get; set; }

    public string? GhiChu { get; set; }

    public DateTime NgayGui { get; set; } = DateTime.Now;

    public string TrangThai { get; set; } = "Chờ xử lý";

    public LopHoc? LopHoc { get; set; }
}
