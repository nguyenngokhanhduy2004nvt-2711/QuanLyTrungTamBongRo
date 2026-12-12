using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Models.Entities;

namespace NguyenNgoKhanhDuy_DH52200571.Data;

public class BongRoContext : DbContext
{
    public BongRoContext(DbContextOptions<BongRoContext> options) : base(options) { }

    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<HuanLuyenVien> HuanLuyenViens => Set<HuanLuyenVien>();
    public DbSet<PhuHuynh> PhuHuynhs => Set<PhuHuynh>();
    public DbSet<HocVien> HocViens => Set<HocVien>();
    public DbSet<KhoaHoc> KhoaHocs => Set<KhoaHoc>();
    public DbSet<San> Sans => Set<San>();
    public DbSet<LopHoc> LopHocs => Set<LopHoc>();
    public DbSet<DangKyLop> DangKyLops => Set<DangKyLop>();
    public DbSet<CaHoc> CaHocs => Set<CaHoc>();
    public DbSet<DiemDanh> DiemDanhs => Set<DiemDanh>();
    public DbSet<HocPhi> HocPhis => Set<HocPhi>();
    public DbSet<HoaDon> HoaDons => Set<HoaDon>();
    public DbSet<BangLuong> BangLuongs => Set<BangLuong>();
    public DbSet<GiaoAn> GiaoAns => Set<GiaoAn>();
    public DbSet<ThongBao> ThongBaos => Set<ThongBao>();
    public DbSet<GopY> GopYs => Set<GopY>();
    public DbSet<NhatKy> NhatKys => Set<NhatKy>();
    public DbSet<DangKyHocThu> DangKyHocThus =>Set<DangKyHocThu>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<NguoiDung>().HasIndex(x => x.TenDangNhap).IsUnique();
        b.Entity<HuanLuyenVien>().HasIndex(x => x.NguoiDungId).IsUnique();
        b.Entity<PhuHuynh>().HasIndex(x => x.NguoiDungId).IsUnique();
        b.Entity<DiemDanh>().HasIndex(x => new { x.CaHocId, x.HocVienId }).IsUnique();
        b.Entity<DangKyLop>().HasIndex(x => new { x.HocVienId, x.LopHocId }).IsUnique();
        b.Entity<GiaoAn>().HasIndex(x => new { x.LopHocId, x.NgayTap }).IsUnique();
        b.Entity<HoaDon>().HasIndex(x => x.MaHoaDon).IsUnique();
        b.Entity<BangLuong>().HasIndex(x => new { x.HlvId, x.Nam, x.Thang }).IsUnique();

        // Tên bảng giống tên lớp (NguoiDung, LopHoc...), tiền là số nguyên đồng
        foreach (var et in b.Model.GetEntityTypes())
            et.SetTableName(et.ClrType.Name);

        foreach (var p in b.Model.GetEntityTypes().SelectMany(e => e.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            p.SetColumnType("decimal(18,0)");

        // Không xóa dây chuyền: tránh lỗi "multiple cascade paths" và tránh mất dữ liệu ngoài ý muốn
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
