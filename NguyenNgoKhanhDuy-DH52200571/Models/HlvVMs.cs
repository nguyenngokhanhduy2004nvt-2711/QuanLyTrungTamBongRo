using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NguyenNgoKhanhDuy_DH52200571.Models;

// ---------- Trang chủ HLV ----------
public class HlvTrangChuVM
{
    public string HoTen { get; set; } = "";
    public int? CaDiemDanhId { get; set; }
    public string TenCaDiemDanh { get; set; } = "";
    public List<LichDayItemVM> LichDay { get; set; } = new List<LichDayItemVM>();
    public List<ThongBaoItemVM> ThongBaos { get; set; } = new List<ThongBaoItemVM>();
}

public class LichDayItemVM
{
    public int CaId { get; set; }
    public string Ngay { get; set; } = "";
    public string Gio { get; set; } = "";
    public string TenLop { get; set; } = "";
    public string San { get; set; } = "";
    public string VaiTro { get; set; } = "";
    public string NhanCa { get; set; } = "";
    public bool DaHuy { get; set; }
    public string? LyDoHuy { get; set; }
}
public class CaHienTaiVM
{
    public int CaId { get; set; }
    public string TenLop { get; set; } = "";
    public string San { get; set; } = "";
    public string Gio { get; set; } = "";
}

public class DiemDanhItemVM
{
    public int Id { get; set; }
    public string HoTen { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string? MucDanhGia { get; set; }
    public string? NhanXet { get; set; }
}
public class ThongBaoItemVM
{
    public string Loai { get; set; } = "";
    public string NhanLoai { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public string? NgaySuKien { get; set; }
    public string PhamVi { get; set; } = "";
    public string NgayDang { get; set; } = "";
}

// ---------- Điểm danh (có giáo án) ----------
public class DiemDanhPageVM
{
    public CaHienTaiVM? Ca { get; set; }
    public List<DiemDanhItemVM> HocViens { get; set; } = new List<DiemDanhItemVM>();
    public int LopHocId { get; set; }
    public string NgayCa { get; set; } = "";
    public string NhanGiaoAn { get; set; } = "";
    public GiaoAnItemVM? GiaoAn { get; set; }
}

// ---------- Giáo án ----------
public class GiaoAnItemVM
{
    public int Id { get; set; }
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public string Ngay { get; set; } = "";
    public string TenLop { get; set; } = "";
    public string TrichDoan { get; set; } = "";
}


public class GiaoAnListVM
{
    public List<GiaoAnItemVM> SapToi { get; set; } = new List<GiaoAnItemVM>();
    public List<GiaoAnItemVM> DaQua { get; set; } = new List<GiaoAnItemVM>();
}

public class GiaoAnFormVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn lớp.")]
    public int LopHocId { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayTap { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Tiêu đề từ 2 đến 200 ký tự.")]
    public string? TieuDe { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung giáo án.")]
    [StringLength(4000, ErrorMessage = "Nội dung tối đa 4000 ký tự.")]
    public string? NoiDung { get; set; }

    [BindNever, ValidateNever]
    public List<LopOptionVM> LopOptions { get; set; } = new List<LopOptionVM>();
}