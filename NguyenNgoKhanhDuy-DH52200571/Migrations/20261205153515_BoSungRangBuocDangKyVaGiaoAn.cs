using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenNgoKhanhDuy_DH52200571.Migrations
{
    public partial class BoSungRangBuocDangKyVaGiaoAn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GiaoAn_LopHocId",
                table: "GiaoAn");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLop_HocVienId",
                table: "DangKyLop");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoAn_LopHocId_NgayTap",
                table: "GiaoAn",
                columns: new[] { "LopHocId", "NgayTap" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLop_HocVienId_LopHocId",
                table: "DangKyLop",
                columns: new[] { "HocVienId", "LopHocId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GiaoAn_LopHocId_NgayTap",
                table: "GiaoAn");

            migrationBuilder.DropIndex(
                name: "IX_DangKyLop_HocVienId_LopHocId",
                table: "DangKyLop");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoAn_LopHocId",
                table: "GiaoAn",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyLop_HocVienId",
                table: "DangKyLop",
                column: "HocVienId");
        }
    }
}
