using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Filters;
using NguyenNgoKhanhDuy_DH52200571.Models;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Controllers
{
    [VaiTro(VaiTros.PhuHuynh)]
    public class PhuHuynhController : Controller
    {
        private readonly BongRoContext _db;

        public PhuHuynhController(BongRoContext db)
        {
            _db = db;
        }

        private async Task<(PhuHuynh? PhuHuynh, List<ConOptionVM> DsCon, ConOptionVM? ConChon, string TenPhuHuynh)> LayPhuHuynhVaConAsync(int? hocVienId)
        {
            int? nguoiDungId = null;
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out var parsedClaimId))
                nguoiDungId = parsedClaimId;
            else if (HttpContext.Session.GetInt32("UserId") is int sessionUserId)
                nguoiDungId = sessionUserId;

            var phuHuynh = nguoiDungId.HasValue
                ? await _db.PhuHuynhs
                    .Include(p => p.NguoiDung)
                    .FirstOrDefaultAsync(p => p.NguoiDungId == nguoiDungId.Value)
                : await _db.PhuHuynhs
                    .Include(p => p.NguoiDung)
                    .FirstOrDefaultAsync();

            var tenPhuHuynh = phuHuynh?.NguoiDung?.HoTen
                ?? HttpContext.Session.GetString("HoTen")
                ?? "phụ huynh";

            if (phuHuynh == null)
                return (null, new List<ConOptionVM>(), null, tenPhuHuynh);

            var dsCon = await _db.HocViens
                .Where(h => h.PhuHuynhId == phuHuynh.Id)
                .OrderBy(h => h.Id)
                .Select(h => new ConOptionVM
                {
                    HocVienId = h.Id,
                    HoTen = h.HoTen
                })
                .ToListAsync();

            var conChon = dsCon.FirstOrDefault(c => c.HocVienId == hocVienId) ?? dsCon.FirstOrDefault();
            return (phuHuynh, dsCon, conChon, tenPhuHuynh);
        }

        public async Task<IActionResult> Index(int? hocVienId)
        {
            var (phuHuynh, dsCon, conChon, tenPhuHuynh) = await LayPhuHuynhVaConAsync(hocVienId);

            var vm = new PhuHuynhHomeVM
            {
                TenPhuHuynh = tenPhuHuynh,
                DanhSachCon = dsCon
            };

            if (phuHuynh == null || conChon == null)
                return View(vm);

            vm.HocVienDangChonId = conChon.HocVienId;
            vm.TenHocVienDangChon = conChon.HoTen;

            var bayGio = DateTime.Now;
            var vi = new CultureInfo("vi-VN");

            var lopHocIds = await _db.DangKyLops
                .Where(d => d.HocVienId == conChon.HocVienId && d.TrangThai != TrangThaiDangKy.TuChoi)
                .Select(d => d.LopHocId)
                .Distinct()
                .ToListAsync();

            // Đăng ký lớp & HLV chính của học viên
            var dangKy = await _db.DangKyLops
                .Include(d => d.LopHoc)
                    .ThenInclude(l => l.HlvChinh)
                        .ThenInclude(h => h.NguoiDung)
                .Where(d => d.HocVienId == conChon.HocVienId)
                .OrderByDescending(d => d.TrangThai == TrangThaiDangKy.DaKichHoat)
                .ThenByDescending(d => d.Id)
                .FirstOrDefaultAsync();

            if (dangKy != null)
            {
                vm.TenHlv = dangKy.LopHoc?.HlvChinh?.NguoiDung?.HoTen ?? "Huấn luyện viên";
                vm.TrangThaiDangKy = dangKy.TrangThai == TrangThaiDangKy.DaKichHoat
                    ? "Đang hoạt động"
                    : dangKy.TrangThai;

                var caSapToi = await _db.CaHocs
                    .Include(c => c.San)
                    .Where(c => c.LopHocId == dangKy.LopHocId
                             && c.TrangThai != TrangThaiCa.DaHuy
                             && c.GioBatDau >= bayGio)
                    .OrderBy(c => c.GioBatDau)
                    .FirstOrDefaultAsync();

                if (caSapToi != null)
                {
                    vm.TenLopSapToi = dangKy.LopHoc?.Ten ?? "Lớp học";
                    var thu = caSapToi.GioBatDau.ToString("dddd", vi);
                    thu = char.ToUpper(thu[0]) + thu.Substring(1);
                    vm.ThongTinCaSapToi = $"{thu} {caSapToi.GioBatDau:dd/MM} · {caSapToi.GioBatDau:HH:mm} – {caSapToi.GioKetThuc:HH:mm} · {caSapToi.San?.Ten ?? "Sân tập"}";
                }
            }

            // Chuyên cần
            var lichSuDiemDanh = await _db.DiemDanhs
                .Include(d => d.CaHoc)
                    .ThenInclude(c => c.Hlv)
                        .ThenInclude(h => h.NguoiDung)
                .Where(d => d.HocVienId == conChon.HocVienId)
                .ToListAsync();

            var tongBuoiCoMat = lichSuDiemDanh.Count(d => d.TrangThai == TrangThaiDiemDanh.CoMat);
            var tongBuoiVangCoPhep = lichSuDiemDanh.Count(d => d.TrangThai == TrangThaiDiemDanh.VangCoPhep);
            var tongBuoiTinh = lichSuDiemDanh.Count;

            vm.SoBuoiDaThamGia = tongBuoiCoMat;
            vm.ChuyenCanPhanTram = tongBuoiTinh > 0
                ? (int)Math.Round((double)tongBuoiCoMat * 100 / tongBuoiTinh)
                : 100;
            vm.MoTaChuyenCan = tongBuoiVangCoPhep > 0
                ? $"{tongBuoiVangCoPhep} buổi nghỉ có phép"
                : "Chuyên cần ổn định";

            // Học phí
            var hocPhi = await _db.HocPhis
                .Where(h => h.HocVienId == conChon.HocVienId)
                .OrderByDescending(h => h.TrangThai == TrangThaiHocPhi.DangHieuLuc)
                .ThenByDescending(h => h.Id)
                .FirstOrDefaultAsync();

            if (hocPhi != null)
            {
                vm.SoBuoiConLai = hocPhi.SoBuoiConLai;
                vm.TongSoBuoi = hocPhi.TongSoBuoi;
                vm.TrangThaiHocPhi = hocPhi.SoBuoiConLai <= 2 ? "Sắp hết hạn" : "Còn hiệu lực";
            }

            // Nhận xét & đánh giá mới nhất từ buổi tập gần nhất
            var nhanXetGanNhat = lichSuDiemDanh
                .Where(d => !string.IsNullOrWhiteSpace(d.NhanXet) || !string.IsNullOrWhiteSpace(d.MucDanhGia))
                .OrderByDescending(d => d.CaHoc?.GioBatDau ?? DateTime.MinValue)
                .ThenByDescending(d => d.ThoiGianLuu)
                .FirstOrDefault();

            if (nhanXetGanNhat != null)
            {
                var label = nhanXetGanNhat.MucDanhGia == MucDanhGia.Dat
                    ? "Đạt"
                    : nhanXetGanNhat.MucDanhGia == MucDanhGia.CanCoGang
                        ? "Cần cố gắng"
                        : (nhanXetGanNhat.MucDanhGia ?? "");

                vm.NhanXetMoiNhat = new NhanXetMoiVM
                {
                    MucDanhGia = nhanXetGanNhat.MucDanhGia,
                    MucDanhGiaLabel = label,
                    NhanXet = nhanXetGanNhat.NhanXet ?? "Đã ghi nhận đánh giá buổi tập.",
                    TenHlv = nhanXetGanNhat.CaHoc?.Hlv?.NguoiDung?.HoTen ?? "Huấn luyện viên",
                    NgayBuoiTap = nhanXetGanNhat.CaHoc?.GioBatDau ?? nhanXetGanNhat.ThoiGianLuu
                };
            }

            // Thông báo áp dụng cho lớp của học viên hoặc toàn trung tâm
            var dsThongBao = await _db.ThongBaos
                .Include(t => t.LopHoc)
                .Where(t => t.LopHocId == null || (t.LopHocId.HasValue && lopHocIds.Contains(t.LopHocId.Value)))
                .OrderByDescending(t => t.NgayTao)
                .Take(3)
                .ToListAsync();

            vm.ThongBaos = dsThongBao.Select(t => new PhuHuynhThongBaoVM
            {
                Loai = t.Loai,
                TieuDe = t.TieuDe,
                NoiDung = t.NoiDung,
                PhamVi = t.LopHoc?.Ten ?? "Toàn trung tâm",
                NgaySuKien = t.NgaySuKien,
                NgayTao = t.NgayTao
            }).ToList();
            return View(vm);
        }

        public async Task<IActionResult> LichHoc(int? hocVienId)
        {
            var (_, dsCon, conChon, _) = await LayPhuHuynhVaConAsync(hocVienId);
            var vm = new PhuHuynhLichHocVM
            {
                DanhSachCon = dsCon,
                HocVienDangChonId = conChon?.HocVienId,
                TenHocVienDangChon = conChon?.HoTen ?? ""
            };

            if (conChon != null)
            {
                var lopIds = await _db.DangKyLops
                    .Where(d => d.HocVienId == conChon.HocVienId && d.TrangThai != TrangThaiDangKy.TuChoi)
                    .Select(d => d.LopHocId)
                    .Distinct()
                    .ToListAsync();

                var caHocs = await _db.CaHocs
                    .Include(c => c.LopHoc)
                    .Include(c => c.San)
                    .Include(c => c.Hlv).ThenInclude(h => h.NguoiDung)
                    .Where(c => lopIds.Contains(c.LopHocId))
                    .OrderByDescending(c => c.GioBatDau)
                    .Take(30)
                    .ToListAsync();

                vm.DanhSachCaHoc = caHocs.Select(c => new LichHocItemVM
                {
                    TenLop = c.LopHoc?.Ten ?? "Lớp học",
                    TenSan = c.San?.Ten ?? "Sân tập",
                    TenHlv = c.Hlv?.NguoiDung?.HoTen ?? "Huấn luyện viên",
                    GioBatDau = c.GioBatDau,
                    GioKetThuc = c.GioKetThuc,
                    LoaiCa = c.Loai,
                    TrangThaiCa = c.TrangThai,
                    LyDoHuy = c.LyDoHuy,
                    LienKetBanDo = c.San?.LienKetBanDo
                }).ToList();
            }

            return View(vm);
        }

        public async Task<IActionResult> KetQua(int? hocVienId)
        {
            var (_, dsCon, conChon, _) = await LayPhuHuynhVaConAsync(hocVienId);
            var vm = new PhuHuynhKetQuaVM
            {
                DanhSachCon = dsCon,
                HocVienDangChonId = conChon?.HocVienId,
                TenHocVienDangChon = conChon?.HoTen ?? ""
            };

            if (conChon != null)
            {
                var lichSu = await _db.DiemDanhs
                    .Include(d => d.CaHoc).ThenInclude(c => c.LopHoc)
                    .Include(d => d.CaHoc).ThenInclude(c => c.Hlv).ThenInclude(h => h.NguoiDung)
                    .Where(d => d.HocVienId == conChon.HocVienId)
                    .OrderByDescending(d => d.CaHoc.GioBatDau)
                    .ThenByDescending(d => d.Id)
                    .ToListAsync();

                vm.SoBuoiCoMat = lichSu.Count(d => d.TrangThai == TrangThaiDiemDanh.CoMat);
                vm.SoBuoiVangCoPhep = lichSu.Count(d => d.TrangThai == TrangThaiDiemDanh.VangCoPhep);
                vm.SoBuoiVangKhongPhep = lichSu.Count(d => d.TrangThai == TrangThaiDiemDanh.VangKhongPhep);
                vm.ChuyenCanPhanTram = lichSu.Count > 0
                    ? (int)Math.Round((double)vm.SoBuoiCoMat * 100 / lichSu.Count)
                    : 100;

                vm.LichSu = lichSu.Select(d =>
                {
                    var ttLabel = d.TrangThai == TrangThaiDiemDanh.CoMat ? "Có mặt"
                        : d.TrangThai == TrangThaiDiemDanh.VangCoPhep ? "Vắng có phép"
                        : "Vắng không phép";

                    var danhGiaLabel = d.MucDanhGia == MucDanhGia.Dat ? "Đạt"
                        : d.MucDanhGia == MucDanhGia.CanCoGang ? "Cần cố gắng"
                        : (d.MucDanhGia ?? "");

                    return new KetQuaBuoiTapVM
                    {
                        NgayBuoiTap = d.CaHoc?.GioBatDau ?? d.ThoiGianLuu,
                        GioTap = d.CaHoc != null ? $"{d.CaHoc.GioBatDau:HH:mm} – {d.CaHoc.GioKetThuc:HH:mm}" : "",
                        TenLop = d.CaHoc?.LopHoc?.Ten ?? "Lớp học",
                        TenHlv = d.CaHoc?.Hlv?.NguoiDung?.HoTen ?? "Huấn luyện viên",
                        TrangThaiDiemDanh = d.TrangThai,
                        TrangThaiLabel = ttLabel,
                        MucDanhGia = d.MucDanhGia,
                        MucDanhGiaLabel = danhGiaLabel,
                        NhanXet = d.NhanXet
                    };
                }).ToList();
            }

            return View(vm);
        }

        public async Task<IActionResult> HocPhi(int? hocVienId)
        {
            var (_, dsCon, conChon, _) = await LayPhuHuynhVaConAsync(hocVienId);
            var vm = new PhuHuynhHocPhiVM
            {
                DanhSachCon = dsCon,
                HocVienDangChonId = conChon?.HocVienId,
                TenHocVienDangChon = conChon?.HoTen ?? ""
            };

            if (conChon != null)
            {
                var dsHocPhi = await _db.HocPhis
                    .Include(h => h.LopHoc)
                    .Where(h => h.HocVienId == conChon.HocVienId)
                    .OrderByDescending(h => h.Id)
                    .ToListAsync();

                var hpIds = dsHocPhi.Select(h => h.Id).ToList();
                var hoaDons = await _db.HoaDons
                    .Where(hd => hpIds.Contains(hd.HocPhiId))
                    .OrderByDescending(hd => hd.Id)
                    .ToListAsync();

                vm.DanhSachHocPhi = dsHocPhi.Select(h =>
                {
                    var hd = hoaDons.FirstOrDefault(x => x.HocPhiId == h.Id);
                    var ttLabel = h.TrangThai == TrangThaiHocPhi.DangHieuLuc ? "Đang hiệu lực"
                        : h.TrangThai == TrangThaiHocPhi.ChoThanhToan ? "Chờ thanh toán"
                        : "Hết hạn";

                    return new HocPhiChiTietVM
                    {
                        Id = h.Id,
                        TenLop = h.LopHoc?.Ten ?? "Lớp học",
                        TongSoBuoi = h.TongSoBuoi,
                        SoBuoiConLai = h.SoBuoiConLai,
                        NgayKichHoat = h.NgayKichHoat,
                        NgayHetHan = h.NgayHetHan,
                        TrangThai = h.TrangThai,
                        TrangThaiLabel = ttLabel,
                        MaHoaDon = hd?.MaHoaDon,
                        SoTien = hd?.SoTien,
                        TrangThaiHoaDon = hd?.TrangThai
                    };
                }).ToList();
            }

            return View(vm);
        }
    }
}