using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenNgoKhanhDuy_DH52200571.Migrations
{
    public partial class ThemEmailNguoiDung : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "NguoiDung",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "NguoiDung");
        }
    }
}
