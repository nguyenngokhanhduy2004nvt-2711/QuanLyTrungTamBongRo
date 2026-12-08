# BÁO CÁO TIẾN ĐỘ – TUẦN 9

- Đề tài: Website quản lý trung tâm bóng rổ.
- Sinh viên: Nguyễn Ngô Khánh Duy.
- Ngày cập nhật: 08/12/2026.
- Repository: https://github.com/nguyenngokhanhduy2004nvt-2711/QuanLyTrungTamBongRo
- Commit tham chiếu: `d1db7c4` (04/12/2026); các thay đổi sau commit này chưa được xác nhận đã commit.

## Công việc đã thực hiện
- Tiếp tục kiểm tra các trường hợp trùng lịch và bổ sung ảnh minh chứng (FR-04).
- Bổ sung/kiểm tra màn hình đối chiếu công nợ học viên (FR-06).
- Kiểm tra luồng gửi email khi Admin xác nhận hóa đơn (FR-10).
- Kiểm tra giao diện ở chiều rộng 375 px (NFR-06).
- Rà soát database chính `TrungTamBongRo` trên SQL Server Express: ONLINE, có 19 bảng nghiệp vụ.
- Thử triển khai Docker Compose.

## Ảnh minh chứng
- `evidence/04_BaoCaoTuan9/T9_03_TC-FR04-05_ChongTrungLich.png`
- `evidence/04_BaoCaoTuan9/T9_10_DoiChieuCongNoHocVien.png`
- `evidence/04_BaoCaoTuan9/T9_12_NFR-06_Mobile375px.png`
- `evidence/04_BaoCaoTuan9/T9_13_FR-10_GuiEmail.png`

## Khó khăn Docker
Máy kiểm thử có khoảng 3.858 MB RAM vật lý, còn trống khoảng 478 MB; Docker Engine nhận khoảng 1.744 GiB. Container SQL Server 2022 dừng với thông báo yêu cầu tối thiểu 2.000 MB RAM. Vì container cơ sở dữ liệu không chạy, container ứng dụng không thể kết nối database. Do đó NFR-04 chưa được xác nhận đạt trên máy này.

Database `TrungTamBongRo` trên SQL Server Express cài trực tiếp Windows vẫn hoạt động. Không xóa volume hoặc thay đổi dữ liệu database chính để xử lý lỗi Docker.

## Công việc còn lại
- Bổ sung kiểm thử và ảnh/log cho FR còn thiếu, đặc biệt đăng nhập đủ ba vai trò, điểm danh và báo cáo.
- Đối chiếu công nợ với phép tính tay và kiểm tra email với SMTP.
- Chỉ đánh dấu NFR-04 đạt sau khi Docker Compose chạy thành công và truy cập được trang đăng nhập.
- Cập nhật bảng truy vết và commit các thay đổi sau khi rà soát.
