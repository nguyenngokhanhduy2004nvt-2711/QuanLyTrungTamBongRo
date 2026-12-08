# BÁO CÁO TIẾN ĐỘ – TUẦN 8

- Đề tài: Website quản lý trung tâm bóng rổ.
- Sinh viên: Nguyễn Ngô Khánh Duy.
- Repository: https://github.com/nguyenngokhanhduy2004nvt-2711/QuanLyTrungTamBongRo

## Công việc đã thực hiện/được ghi nhận
- Tiếp tục hoàn thiện quy tắc nghiệp vụ FR-04: kiểm tra trùng lịch, sân, huấn luyện viên và trợ giảng.
- Bổ sung/kiểm tra phần hiển thị và tổng hợp công nợ học viên (FR-06).
- Phát triển phần gửi email khi Admin xác nhận hóa đơn (FR-10).
- Rà soát quyền truy cập phía máy chủ (NFR-02) và kiểm tra dữ liệu đầu vào.
- Tiếp tục chuẩn bị ca kiểm thử thủ công và tổ chức thư mục lưu minh chứng.

## Tài liệu liên quan
- `tests/README.md`, `tests/test_cases.csv`: ca kiểm thử thủ công.
- `docs/truy_vet.csv` và `truy_vet.csv`: bảng truy vết yêu cầu.
- `evidence/03_BaoCaoGiuaKy/`: ảnh kiểm thử trùng lịch, sĩ số, phân quyền và giới hạn đăng ký học thử.

## Tồn tại
- Chưa xác nhận có bộ kiểm thử tự động.
- Chưa đủ bằng chứng cho toàn bộ các ca FR-04, FR-06 và FR-10.
- Chưa xác nhận Docker Compose hoạt động thành công.

## Kế hoạch tuần 9
- Ghi nhận các ca kiểm thử FR-04, FR-06 và FR-10.
- Kiểm tra giao diện ở chiều rộng 375 px (NFR-06).
- Kiểm tra Docker Compose và ghi rõ nguyên nhân nếu môi trường không đáp ứng.

> Nội dung tuần 8 được tổng hợp từ mã nguồn và hồ sơ tiến độ; các ảnh phát sinh tuần 9 được tách riêng, không tính ngược vào tuần 8.
