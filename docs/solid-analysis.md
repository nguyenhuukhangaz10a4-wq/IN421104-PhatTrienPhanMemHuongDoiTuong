# Phân tích vi phạm SOLID trong `ClubManager.cs`

Tài liệu này phân tích các vi phạm nguyên tắc SOLID trong mã nguồn starter `Ch02.Refactor/ClubManager.cs` (lưu tại nhánh `main` trước khi refactor), theo cấu trúc: **vị trí dòng — nguyên tắc vi phạm — lý do cụ thể — hậu quả — hướng khắc phục**.

---

## 1. Lớp `ClubManager` ôm đồm quá nhiều trách nhiệm (God Class)

> Dòng 28–117 (đặc biệt `CreateClub` dòng 35–64, `AddMemberToClub` dòng 67–84, `CreateEvent` dòng 88–99, `PrintClubReport` dòng 103–113) vi phạm **SRP (Single Responsibility Principle)** vì một class và các method gộp chung nhiều lý do thay đổi: kiểm tra hợp lệ dữ liệu, lưu trữ danh sách `_clubs`/`_members`, ghi file log, gửi thông báo và xuất báo cáo. Hậu quả: mọi thay đổi nhỏ ở một khía cạnh đều phải sửa chung class `ClubManager`, dễ gây lỗi dây chuyền và rất khó viết unit test cô lập.

- **Bằng chứng trong code:**
  - `CreateClub` (dòng 35–64): cùng lúc validate tên CLB (dòng 38–41), tạo và lưu CLB (dòng 44–45), ghi log ra file (dòng 48), và rẽ nhánh gửi thông báo email (dòng 52–63).
  - `AddMemberToClub` (dòng 67–84): vừa kiểm tra sĩ số tối đa 50 thành viên (dòng 72–73), vừa thêm thành viên (dòng 75–76), vừa ghi log file (dòng 79), vừa gửi cả email và Slack (dòng 82–83).
  - `ClubManager` đồng thời quản lý dữ liệu nội bộ `_clubs`, `_members`, `_logFilePath` (dòng 30–32) lẫn toàn bộ luồng nghiệp vụ và báo cáo.
- **Hướng khắc phục:**
  - Chuyển quy tắc nghiệp vụ của thực thể về lớp Domain (`Club.Create`, `Club.HasRoom`, `Event.Register`, `Event.CheckIn`, `Event.AttendanceRate`).
  - Tách `ClubManager` thành các service nhỏ theo từng trách nhiệm: `ClubService`, `EventService`, `ReportService`, cùng các abstraction `IAppLogger`, `INotificationService`, và các Repository riêng.

---

## 2. Rẽ nhánh `if / else` theo đuôi email và gắn cứng kênh thông báo

> Dòng 52–63 (`CreateClub`), dòng 82–83 (`AddMemberToClub`) và dòng 96–97 (`CreateEvent`) vi phạm **OCP (Open/Closed Principle)** vì chọn kênh thông báo bằng chuỗi `if / else if / else` theo đuôi email (`@gmail.com`, `@yahoo.com`) và gắn cứng lời gọi `Console.WriteLine` cho Email/Slack thay vì mở rộng qua abstraction. Hậu quả: mỗi khi cần thêm kênh thông báo mới (SMS, Slack, Push) hoặc bổ sung hành động mới khi tạo sự kiện, lập trình viên phải sửa trực tiếp code cũ đang hoạt động ổn định.

- **Bằng chứng trong code:**
  ```csharp
  // Dòng 52–63
  if (presidentEmail.Contains("@gmail.com"))
      Console.WriteLine($"Sending Gmail notification to {presidentEmail}");
  else if (presidentEmail.Contains("@yahoo.com"))
      Console.WriteLine($"Sending Yahoo notification to {presidentEmail}");
  else
      Console.WriteLine($"Sending generic email to {presidentEmail}");
  ```
  - Dòng 82–83 gửi cứng Email và Slack; dòng 96–97 gửi cứng Email tới từng thành viên ngay trong `CreateEvent`.
- **Hướng khắc phục:**
  - Định nghĩa interface `INotificationService` với các cài đặt riêng (`EmailNotificationService`, `SmsNotificationService`, `SlackNotificationService`) và dùng **Factory Pattern** (`INotificationServiceFactory` / `NotificationServiceFactory`) để tạo dịch vụ theo `NotificationChannel`.
  - Áp dụng **Observer Pattern** (`IEventObserver`, `EmailNotifier`, `LogNotifier`) để `EventService` chỉ phát sự kiện cho các observer đã đăng ký, không biết chi tiết gửi thông báo hay ghi log.

---

## 3. Gắn cứng định dạng báo cáo trong `PrintClubReport`

> Dòng 103–113 (`PrintClubReport`) vi phạm đồng thời **SRP** và **OCP** vì trộn logic thống kê dữ liệu với cách định dạng in trực tiếp ra `Console` (dòng 108) và ghi file log (dòng 111). Hậu quả: khi cần thêm định dạng xuất báo cáo mới (CSV, JSON, Markdown) phải sửa thẳng vào method cũ hoặc nhân bản mã thống kê, dễ phát sinh sai lệch dữ liệu giữa các định dạng.

- **Hướng khắc phục:**
  - Tách `ReportService` chỉ làm nhiệm vụ tổng hợp thống kê (`ClubStat`), còn việc định dạng giao cho **Strategy Pattern** thông qua `IReportStrategy` (`ConsoleReportStrategy`, `CsvReportStrategy`).

---

## 4. Phụ thuộc trực tiếp vào hạ tầng ghi file và giao diện Console

> Dòng 32, 48, 79, 94, 111 (gọi `File.AppendAllText(_logFilePath, ...)`) và dòng 54, 58, 62, 82, 83, 97, 108 (gọi `Console.WriteLine(...)`) vi phạm **DIP (Dependency Inversion Principle)** vì module nghiệp vụ cấp cao phụ thuộc trực tiếp vào chi tiết hạ tầng cấp thấp (hệ thống file đĩa và Console) thay vì phụ thuộc vào abstraction. Hậu quả: không thể thay thế cơ chế ghi log (ví dụ chuyển từ file sang Console hoặc logger hệ thống) nếu không sửa code nghiệp vụ, và unit test sẽ tạo tác dụng phụ ghi file `club-log.txt` ra ổ đĩa.

- **Hướng khắc phục:**
  - Tạo abstraction `IAppLogger` (`ConsoleLogger`, `FileLogger`) và `INotificationService`.
  - Tiêm (inject) toàn bộ phụ thuộc qua constructor; chỉ khởi tạo (`new`) các lớp cụ thể tại Composition Root (`Program.cs`).

---

## 5. Lưu trữ trực tiếp bằng `List<T>` và thiếu phân tách giao diện kho dữ liệu

> Dòng 30–31 (`private readonly List<Club> _clubs`, `private readonly List<Member> _members`) và dòng 116 (`public List<Club> GetAllClubs() => _clubs;`) vi phạm **DIP** và **ISP (Interface Segregation Principle)** (đồng thời phá vỡ đóng gói khi trả về trực tiếp danh sách nội bộ có thể bị chỉnh sửa từ bên ngoài). Hậu quả: không thể đổi nơi lưu trữ từ RAM sang CSDL hoặc gắn thêm hành vi ghi log truy cập mà không sửa toàn bộ `ClubManager`; các thành phần chỉ cần thao tác CLB bị ép gắn chung với dữ liệu thành viên và sự kiện.

- **Hướng khắc phục:**
  - Tách 3 interface nhỏ theo từng thực thể (ISP): `IClubRepository`, `IMemberRepository`, `IEventRepository` (trả về `IReadOnlyList<T>`) cùng các bản cài đặt `InMemory*`.
  - Dùng **Decorator Pattern** (`LoggingClubRepository`) bọc `IClubRepository` để ghi log mọi truy cập mà không sửa `InMemoryClubRepository` hay các service.

---

## 6. Bảng tổng hợp ánh xạ Vi phạm -> Thiết kế sau Refactor

| # | Vị trí trong `ClubManager.cs` | Nguyên tắc | Giải pháp sau Refactor |
|---|---|---|---|
| 1 | Dòng 28–117 (`ClubManager`) | **SRP** | Tách `ClubService`, `EventService`, `ReportService`; đưa luật nghiệp vụ về `Club`, `Event` |
| 2 | Dòng 52–63, 82–83 | **OCP** | `INotificationService` + **Factory** (`NotificationServiceFactory`) |
| 3 | Dòng 88–99 (`CreateEvent`) | **SRP, OCP** | **Observer** (`IEventObserver`, `EmailNotifier`, `LogNotifier`) |
| 4 | Dòng 103–113 (`PrintClubReport`) | **SRP, OCP** | **Strategy** (`IReportStrategy`, `ConsoleReportStrategy`, `CsvReportStrategy`) |
| 5 | Dòng 32, 48, 79, 94, 111 | **DIP** | `IAppLogger` (`ConsoleLogger`, `FileLogger`) tiêm qua constructor |
| 6 | Dòng 30–31, 116 (`_clubs`, `_members`) | **DIP, ISP** | `IClubRepository`, `IMemberRepository`, `IEventRepository` + **Decorator** (`LoggingClubRepository`) |
