using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenNgoKhanhDuy_DH52200571.Migrations
{
    public partial class AddLoaiNgaySuKienThongBao : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuongDanTep",
                table: "GiaoAn");

            migrationBuilder.RenameColumn(
                name: "NgayTai",
                table: "GiaoAn",
                newName: "NgayTap");

            migrationBuilder.AddColumn<string>(
                name: "Loai",
                table: "ThongBao",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySuKien",
                table: "ThongBao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayCapNhat",
                table: "GiaoAn",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NoiDung",
                table: "GiaoAn",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Loai",
                table: "ThongBao");

            migrationBuilder.DropColumn(
                name: "NgaySuKien",
                table: "ThongBao");

            migrationBuilder.DropColumn(
                name: "NgayCapNhat",
                table: "GiaoAn");

            migrationBuilder.DropColumn(
                name: "NoiDung",
                table: "GiaoAn");

            migrationBuilder.RenameColumn(
                name: "NgayTap",
                table: "GiaoAn",
                newName: "NgayTai");

            migrationBuilder.AddColumn<string>(
                name: "DuongDanTep",
                table: "GiaoAn",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");
        }
    }
}
