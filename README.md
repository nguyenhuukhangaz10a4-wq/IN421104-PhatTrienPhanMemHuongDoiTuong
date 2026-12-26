# Ch01 — Phân tích yêu cầu và Domain Modeling EduHub

Bài tập chương 1 (HĐ1.3; CLO1, CLO4, CLO5). Domain **EduHub** gồm 5 entity: `Member`, `Club`, `Event`, `Registration`, `CheckIn`.

## Cấu trúc thư mục

- `docs/user-stories.md`: 6 User Story phủ đủ 3 vai trò (Sinh viên, Ban CLB, Admin), mỗi story có 2 tiêu chí nghiệm thu (Given/When/Then).
- `docs/class-diagram.md`: sơ đồ lớp sơ bộ bằng Mermaid cho 5 class, ghi rõ thuộc tính, phương thức, khoá ngoại và bội số quan hệ.
- `Ch01.Console/Domain/`: cài đặt 5 domain entity (`Member`, `Club`, `Event`, `Registration`, `CheckIn`) áp dụng đóng gói (`private set`, constructor `private`, factory `Create(...)`, kiểm tra bất biến nghiệp vụ và dùng hằng số thay cho magic string).
- `Ch01.Console/Program.cs`: chương trình console chạy đầy đủ luồng nghiệp vụ từ tạo CLB, thêm thành viên, tạo sự kiện, đăng ký, xác nhận, check-in, in báo cáo tham dự đến kiểm tra quy tắc nghiệp vụ.

## Thiết kế chính

- Tất cả thuộc tính dùng `private set`; khởi tạo bắt buộc qua factory `Create(...)` có kiểm tra dữ liệu đầu vào.
- Danh sách thành viên của `Club` chỉ đọc (`IReadOnlyList<Member>`); muốn thêm phải gọi `AddMember(...)` (chặn `null` và thành viên trùng).
- Quy tắc nghiệp vụ nằm trong entity:
  - `Registration.Confirm()` chỉ hợp lệ khi đang `Pending`; `Cancelled` là trạng thái cuối.
  - `CheckIn.Create()` chỉ cho phép phiếu ở trạng thái `Confirmed` và hình thức hợp lệ (`Manual` hoặc `QrCode`).
- Trạng thái và hình thức điểm danh dùng hằng số (`RegistrationStatus`, `CheckInMethod`) và `enum` (`MemberStatus`).

## Build và chạy

```bash
dotnet build Ch01.Console.sln
dotnet run --project Ch01.Console
```
