# Session 13 – CI Pipeline for Web API

Sinh viên: Nguyễn Hoàng Vũ – MSSV 1645360


- Link GitHub Repository: https://github.com/HoangVu-Dev/Azure_LibraryDocker
- File workflow: `.github/workflows/ci.yml`

## Câu 1. CI là gì? CI giúp ích gì trong quá trình phát triển phần mềm?

**CI (Continuous Integration – Tích hợp liên tục)** là cách làm việc trong đó lập trình viên đưa code lên kho chung (GitHub) thường xuyên, và mỗi lần đưa lên, một hệ thống tự động (ở đây là GitHub Actions) sẽ tải code về, restore package, build và chạy Unit Test.

CI giúp:

- **Phát hiện lỗi sớm**: code không build được hoặc làm hỏng chức năng cũ bị phát hiện ngay sau khi push, khi lỗi còn nhỏ và dễ sửa.
- **Không phụ thuộc máy cá nhân**: build trên máy sạch của GitHub, tránh tình trạng "máy em chạy được".
- **Tiết kiệm thời gian**: không phải build và test bằng tay mỗi lần.
- **Làm việc nhóm an toàn hơn**: code của nhiều người được kiểm tra trước khi gộp vào nhánh `main`, nhánh chính luôn ở trạng thái chạy được.
- **Có lịch sử rõ ràng**: mỗi lần chạy pipeline đều ghi lại commit nào, ai đẩy, thành công hay thất bại, lỗi ở bước nào.

## Câu 2. CI và CD khác nhau như thế nào?

| | CI – Continuous Integration | CD – Continuous Delivery / Deployment |
|---|---|---|
| Mục đích | Kiểm tra code mới có tích hợp được không | Đưa phiên bản đã kiểm tra tới môi trường chạy |
| Công việc | Restore, build, chạy Unit Test | Đóng gói (publish, Docker image), triển khai lên server / Azure |
| Kết quả | Biết code đúng hay sai (pipeline xanh / đỏ) | Ứng dụng mới được cập nhật cho người dùng |
| Thứ tự | Chạy trước | Chạy sau khi CI thành công |

- **Continuous Delivery**: code qua CI luôn ở trạng thái sẵn sàng triển khai, nhưng bước triển khai lên production vẫn do người bấm duyệt.
- **Continuous Deployment**: tự động triển khai lên production luôn, không cần người duyệt.

Tóm lại: CI trả lời câu hỏi "code này có đúng không", còn CD trả lời câu hỏi "đưa code đúng đó tới người dùng thế nào".
