using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenNgoKhanhDuy_DH52200571.Migrations
{
    public partial class KhoiTaoHeThongBongRo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KhoaHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TongSoBuoi = table.Column<int>(type: "int", nullable: false),
                    HanSuDungNgay = table.Column<int>(type: "int", nullable: false),
                    DangMo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaHoc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DaDuyet = table.Column<bool>(type: "bit", nullable: false),
                    BiKhoa = table.Column<bool>(type: "bit", nullable: false),
                    SoLanSaiMatKhau = table.Column<int>(type: "int", nullable: false),
                    KhoaDen = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDung", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "San",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LienKetBanDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DangMo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_San", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GopY",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiGuiId = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GopY", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GopY_NguoiDung_NguoiGuiId",
                        column: x => x.NguoiGuiId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HuanLuyenVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: false),
                    ThuLaoCa = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    ThuLaoTroGiang = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TaiKhoanNganHang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuanLuyenVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HuanLuyenVien_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhatKy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiThaoTacId = table.Column<int>(type: "int", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DoiTuong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DoiTuongId = table.Column<int>(type: "int", nullable: false),
                    GiaTriCu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GiaTriMoi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhatKy_NguoiDung_NguoiThaoTacId",
                        column: x => x.NguoiThaoTacId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhuHuynh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: false),
                    LienHeKhanCap = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuHuynh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhuHuynh_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BangLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HlvId = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    SoCa = table.Column<int>(type: "int", nullable: false),
                    TongThuLao = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Thuong = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Phat = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    ThucNhan = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangLuong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BangLuong_HuanLuyenVien_HlvId",
                        column: x => x.HlvId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LopHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KhoaHocId = table.Column<int>(type: "int", nullable: false),
                    SiSoToiDa = table.Column<int>(type: "int", nullable: false),
                    HlvChinhId = table.Column<int>(type: "int", nullable: false),
                    HlvTroGiangId = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayKhaiGiang = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LopHoc_HuanLuyenVien_HlvChinhId",
                        column: x => x.HlvChinhId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHoc_HuanLuyenVien_HlvTroGiangId",
                        column: x => x.HlvTroGiangId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHoc_KhoaHoc_KhoaHocId",
                        column: x => x.KhoaHocId,
                        principalTable: "KhoaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HocVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhuHuynhId = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HocVien_PhuHuynh_PhuHuynhId",
                        column: x => x.PhuHuynhId,
                        principalTable: "PhuHuynh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CaHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    SanId = table.Column<int>(type: "int", nullable: false),
                    HlvId = table.Column<int>(type: "int", nullable: false),
                    TroGiangId = table.Column<int>(type: "int", nullable: true),
                    HlvGocId = table.Column<int>(type: "int", nullable: true),
                    GioBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LyDoHuy = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaHoc_HuanLuyenVien_HlvGocId",
                        column: x => x.HlvGocId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaHoc_HuanLuyenVien_HlvId",
                        column: x => x.HlvId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaHoc_HuanLuyenVien_TroGiangId",
                        column: x => x.TroGiangId,
                        principalTable: "HuanLuyenVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaHoc_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaHoc_San_SanId",
                        column: x => x.SanId,
                        principalTable: "San",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GiaoAn",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DuongDanTep = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    NgayTai = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoAn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaoAn_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThongBao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LopHocId = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThongBao_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DangKyLop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(type: "int", nullable: false),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyLop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DangKyLop_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DangKyLop_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HocPhi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(type: "int", nullable: false),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    TongSoBuoi = table.Column<int>(type: "int", nullable: false),
                    SoBuoiConLai = table.Column<int>(type: "int", nullable: false),
                    NgayKichHoat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocPhi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HocPhi_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HocPhi_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiemDanh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaHocId = table.Column<int>(type: "int", nullable: false),
                    HocVienId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NhanXet = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MucDanhGia = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ThoiGianLuu = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemDanh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiemDanh_CaHoc_CaHocId",
                        column: x => x.CaHocId,
                        principalTable: "CaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiemDanh_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDon",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocPhiId = table.Column<int>(type: "int", nullable: false),
                    MaHoaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    NgayDong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HinhThuc = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDon", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HoaDon_HocPhi_HocPhiId",
                        column: x => x.HocPhiId,
                        principalTable: "HocPhi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_HlvId_Nam_Thang",
                table: "BangLuong",
                columns: new[] { "HlvId", "Nam", "Thang" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaHoc_HlvGocId",
                table: "CaHoc",
                column: "HlvGocId");

            migrationBuilder.CreateIndex(
                name: "IX_CaHoc_HlvId",
                table: "CaHoc",
                column: "HlvId");

            migrationBuilder.CreateIndex(
                name: "IX_CaHoc_LopHocId",
                table: "CaHoc",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_CaHoc_SanId",
                table: "CaHoc",
                column: "SanId");

            migrationBuilder.CreateIndex(
                name: "IX_CaHoc_TroGiangId",
                table: "CaHoc",
                column: "TroGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLop_HocVienId",
                table: "DangKyLop",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLop_LopHocId",
                table: "DangKyLop",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanh_CaHocId_HocVienId",
                table: "DiemDanh",
                columns: new[] { "CaHocId", "HocVienId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanh_HocVienId",
                table: "DiemDanh",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoAn_LopHocId",
                table: "GiaoAn",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_GopY_NguoiGuiId",
                table: "GopY",
                column: "NguoiGuiId");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_HocPhiId",
                table: "HoaDon",
                column: "HocPhiId");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_MaHoaDon",
                table: "HoaDon",
                column: "MaHoaDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HocPhi_HocVienId",
                table: "HocPhi",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_HocPhi_LopHocId",
                table: "HocPhi",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_PhuHuynhId",
                table: "HocVien",
                column: "PhuHuynhId");

            migrationBuilder.CreateIndex(
                name: "IX_HuanLuyenVien_NguoiDungId",
                table: "HuanLuyenVien",
                column: "NguoiDungId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_HlvChinhId",
                table: "LopHoc",
                column: "HlvChinhId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_HlvTroGiangId",
                table: "LopHoc",
                column: "HlvTroGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_KhoaHocId",
                table: "LopHoc",
                column: "KhoaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDung_TenDangNhap",
                table: "NguoiDung",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhatKy_NguoiThaoTacId",
                table: "NhatKy",
                column: "NguoiThaoTacId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuHuynh_NguoiDungId",
                table: "PhuHuynh",
                column: "NguoiDungId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_LopHocId",
                table: "ThongBao",
                column: "LopHocId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BangLuong");

            migrationBuilder.DropTable(
                name: "DangKyLop");

            migrationBuilder.DropTable(
                name: "DiemDanh");

            migrationBuilder.DropTable(
                name: "GiaoAn");

            migrationBuilder.DropTable(
                name: "GopY");

            migrationBuilder.DropTable(
                name: "HoaDon");

            migrationBuilder.DropTable(
                name: "NhatKy");

            migrationBuilder.DropTable(
                name: "ThongBao");

            migrationBuilder.DropTable(
                name: "CaHoc");

            migrationBuilder.DropTable(
                name: "HocPhi");

            migrationBuilder.DropTable(
                name: "San");

            migrationBuilder.DropTable(
                name: "HocVien");

            migrationBuilder.DropTable(
                name: "LopHoc");

            migrationBuilder.DropTable(
                name: "PhuHuynh");

            migrationBuilder.DropTable(
                name: "HuanLuyenVien");

            migrationBuilder.DropTable(
                name: "KhoaHoc");

            migrationBuilder.DropTable(
                name: "NguoiDung");
        }
    }
}
