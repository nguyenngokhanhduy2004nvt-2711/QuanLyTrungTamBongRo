# Website Quản Lý Trung Tâm Bóng Rổ (`QuanLyTrungTamBongRo`)

Hệ thống quản lý vận hành trung tâm bóng rổ xây dựng trên **ASP.NET Core MVC (.NET 6.0)**, **Entity Framework Core** và **SQL Server**, gồm 3 phân hệ: **Quản trị viên (Admin)**, **Huấn luyện viên (HLV)** và **Phụ huynh**.

## Công nghệ sử dụng
- **Backend & Web Framework:** C#, ASP.NET Core MVC (.NET 6.0), Entity Framework Core
- **Cơ sở dữ liệu:** SQL Server (LocalDB / SQL Server Express)
- **Giao diện:** HTML5, CSS3 thiết kế riêng (`wwwroot/css/bongro.css`, `wwwroot/css/login.css`), JavaScript

## Cấu trúc thư mục
- `src/NguyenNgoKhanhDuy-DH52200571/`: Mã nguồn ứng dụng ASP.NET Core MVC (`Controllers/`, `Models/`, `Views/`, `Data/`, `Filters/`, `Migrations/`, `wwwroot/`, `Program.cs`, `appsettings.json`)
- `docs/`: Tài liệu thiết kế & ERD (`thiet_ke.md`), bảng truy vết (`truy_vet.csv`), báo cáo tuần (`bao_cao_tuan/`)
- `data/sample/`: Dữ liệu mẫu phục vụ kiểm thử và trình bày
- `evidence/` & `tests/`: Minh chứng và tài liệu/kịch bản kiểm thử

## Hướng dẫn chạy dự án cục bộ
1. Mở giải pháp/dự án trong Visual Studio 2022 (hoặc dùng .NET CLI).
2. Kiểm tra chuỗi kết nối cơ sở dữ liệu trong `appsettings.json` hoặc `appsettings.Development.json` cho khớp máy SQL Server.
3. Khôi phục gói và cập nhật cơ sở dữ liệu (nếu chưa có database):
   ```bash
   dotnet restore
   dotnet ef database update