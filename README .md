# Website quản lý trung tâm bóng rổ

Đồ án thực tập tốt nghiệp (SRS-TTTN-N22, Nhóm 23) — Nguyễn Ngô Khánh Duy, DH52200571.
ASP.NET Core 6 MVC, Entity Framework Core 6, SQL Server.

## Dữ liệu mẫu là dữ liệu giả
Toàn bộ học viên, phụ huynh, huấn luyện viên, lớp, ca học, học phí trong hệ thống do `Data/DuLieuMau.cs` sinh ra
và là **dữ liệu giả**. Không nhập thông tin thật của trẻ em, phụ huynh hay trung tâm thật. Hệ thống không có
thanh toán trực tuyến; khoản thu do Admin xác nhận thủ công.

## Tài khoản mẫu
| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị | `admin` | `Admin@123` |
| Huấn luyện viên | `hlv1`, `hlv2`, `hlv3` | `Hlv@12345` |
| Phụ huynh | `ph01` đến `ph20` | `Ph@12345` |

Dữ liệu mẫu chỉ được nạp khi bảng `NguoiDung` còn trống. Muốn nạp lại: xóa database `TrungTamBongRo` rồi chạy lại.
**Không tự thêm tài khoản bằng SQL trước lần chạy đầu tiên**, vì như vậy dữ liệu mẫu sẽ không được nạp.

## Cách 1: Visual Studio hoặc dotnet CLI
1. Cài .NET 6 SDK và SQL Server (Express là đủ).
2. Sửa `DefaultConnection` trong `appsettings.json` cho đúng tên máy chủ SQL của bạn.
3. Chạy `dotnet run` (hoặc nhấn F5 trong Visual Studio). Ứng dụng tự tạo CSDL theo migration và nạp dữ liệu mẫu.
4. Mở địa chỉ HTTPS hiển thị trong cửa sổ chạy, đăng nhập bằng tài khoản mẫu ở trên.

## Cách 2: Docker Compose (một lệnh)
```bash
cp .env.example .env        # rồi sửa SA_PASSWORD
docker compose up --build
```
Mở http://localhost:8080 để vào trang đăng nhập. Muốn xóa sạch dữ liệu: `docker compose down -v`.
SQL Server trong container khởi động chậm; ứng dụng tự thử kết nối lại tối đa 15 lần (khoảng 1 phút).

## Cấu trúc thư mục
- `Controllers/` điều khiển theo vai trò (Admin, Coach, PhuHuynh, DangNhap, Home, DangKyHocThu)
- `Filters/` chặn truy cập theo vai trò (`VaiTroAttribute`)
- `Models/Entities/` thực thể CSDL; `Models/` view model
- `Data/` DbContext và dữ liệu mẫu; `Migrations/` migration EF Core
- `Views/` giao diện Razor; `wwwroot/` CSS và tệp tĩnh


## Tiến độ thực hiện theo tuần

Các báo cáo tiến độ được lưu riêng trong thư mục `docs/bao_cao_tuan/`:

| Tuần | Nội dung |
|---|---|
| [Tuần 7](docs/bao_cao_tuan/tuan_07.md) | Tiếp tục tích hợp đăng nhập, phân quyền và các chức năng quản lý học viên, huấn luyện viên, lớp học; ghi nhận kiểm thử sĩ số và quyền truy cập. |
| [Tuần 8](docs/bao_cao_tuan/tuan_08.md) | Hoàn thiện/kiểm tra quy tắc trùng lịch, công nợ, gửi email và chuẩn bị ca kiểm thử. |
| [Tuần 9](docs/bao_cao_tuan/tuan_09.md) | Bổ sung minh chứng kiểm thử, rà soát database và ghi nhận khó khăn triển khai Docker do giới hạn RAM của máy. |

> Trạng thái trong các báo cáo tuần được tổng hợp từ mã nguồn và ảnh minh chứng hiện có. Những nội dung chưa có kết quả kiểm thử hoặc commit riêng được ghi rõ là cần xác minh; không xem việc có mã nguồn là bằng chứng đã kiểm thử hoàn tất.

## Phạm vi
Có: học viên, phụ huynh, HLV, lớp, ghi danh theo sĩ số, lịch sân không trùng, điểm danh, học phí và công nợ,
đăng ký học thử, cổng phụ huynh, báo cáo. Không có: thanh toán thật, ứng dụng di động native, kết nối hệ thống của Trường.
