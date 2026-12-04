using System.Collections.Generic;

namespace NguyenNgoKhanhDuy_DH52200571.Models
{
    public class BaoCaoVM
    {
        public int Thang { get; set; }
        public int Nam { get; set; }

        public List<SiSoLopVM> SiSoTheoLop { get; set; }
            = new List<SiSoLopVM>();

        public List<ChuyenCanLopVM> ChuyenCan { get; set; }
            = new List<ChuyenCanLopVM>();

        public List<CongNoLopVM> CongNoTheoLop { get; set; }
            = new List<CongNoLopVM>();

        public decimal TongThuThang { get; set; }
        public decimal TongPhaiThu { get; set; }
        public decimal TongDaThu { get; set; }
    }

    public class SiSoLopVM
    {
        public string TenLop { get; set; } = "";
        public int SiSo { get; set; }
        public int ToiDa { get; set; }
    }

    public class ChuyenCanLopVM
    {
        public string TenLop { get; set; } = "";
        public int SoLuot { get; set; }
        public int CoMat { get; set; }
        public int VangCoPhep { get; set; }
        public int VangKhongPhep { get; set; }
    }

    public class CongNoLopVM
    {
        public string TenLop { get; set; } = "";
        public decimal PhaiThu { get; set; }
        public decimal DaThu { get; set; }
    }
}