using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenNgoKhanhDuy_DH52200571.Migrations
{
    public partial class ThemNgayDongYPhuHuynh : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDongYPhuHuynh",
                table: "HocVien",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DangKyHocThu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LopHocId = table.Column<int>(type: "int", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyHocThu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DangKyHocThu_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHocThu_LopHocId",
                table: "DangKyHocThu",
                column: "LopHocId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DangKyHocThu");

            migrationBuilder.DropColumn(
                name: "NgayDongYPhuHuynh",
                table: "HocVien");
        }
    }
}
