using System;
using System.Collections.Generic;

namespace NguyenNgoKhanhDuy_DH52200571.Models;
public class LopOptionVM
{
    public int Id { get; set; }
    public string Ten { get; set; } = "";
}
public class ThongBaoFormVM
{
    public string Loai { get; set; } = "Chung";
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public int? LopHocId { get; set; }
    public DateTime? NgaySuKien { get; set; }
}

public class ThongBaoAdminItemVM
{
    public int Id { get; set; }
    public string Loai { get; set; } = "";
    public string NhanLoai { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public string PhamVi { get; set; } = "";
    public string? NgaySuKien { get; set; }
    public string NgayDang { get; set; } = "";
}

public class ThongBaoAdminVM
{
    public ThongBaoFormVM Form { get; set; } = new ThongBaoFormVM();
    public List<LopOptionVM> LopOptions { get; set; } = new List<LopOptionVM>();
    public List<ThongBaoAdminItemVM> Items { get; set; } = new List<ThongBaoAdminItemVM>();
}