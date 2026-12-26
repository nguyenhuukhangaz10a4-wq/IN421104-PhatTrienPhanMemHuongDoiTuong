# Ch02 — Refactoring EduHub với SOLID và Design Patterns

Bài tập Chương 2: phân tích vi phạm SOLID và refactor God class `ClubManager` thành kiến trúc hướng đối tượng sạch, áp dụng **SOLID** (SRP, OCP, DIP, ISP) cùng 4 Design Pattern (**Factory**, **Decorator**, **Strategy**, **Observer**), có unit test theo mẫu **AAA** (Arrange–Act–Assert) và quy trình Git chuẩn.

## Cấu trúc dự án

| Thư mục / Tệp | Nội dung | Nguyên tắc / Pattern |
|---|---|---|
| `docs/solid-analysis.md` | Phân tích 6 vi phạm SOLID trong `ClubManager.cs` (dòng, nguyên tắc, hậu quả, cách sửa) | SOLID Analysis |
| `Ch02.Refactor/Domain/` | `Club` (`Create`, `HasRoom`), `Member`, `Event` (`Register`, `CheckIn`, `AttendanceRate`) | Quy tắc nghiệp vụ nằm ở Domain |
| `Ch02.Refactor/Logging/` | `IAppLogger`, `ConsoleLogger`, `FileLogger` | **DIP** |
| `Ch02.Refactor/Repositories/` | `IClubRepository`, `IMemberRepository`, `IEventRepository`, `InMemory*`, `LoggingClubRepository` | Repository, **ISP**, **Decorator** |
| `Ch02.Refactor/Notifications/` | `INotificationService`, `Email/Sms/Slack`, `NotificationChannel`, `INotificationServiceFactory`, `NotificationServiceFactory` | **OCP**, **Factory** |
| `Ch02.Refactor/Patterns/Strategies/` | `ClubStat`, `IReportStrategy`, `ConsoleReportStrategy`, `CsvReportStrategy` | **OCP**, **Strategy** |
| `Ch02.Refactor/Patterns/Observers/` | `IEventObserver`, `LogNotifier`, `EmailNotifier` | **OCP**, **Observer** |
| `Ch02.Refactor/Services/` | `IClubService`/`ClubService`, `IEventService`/`EventService`, `IReportService`/`ReportService` | **SRP**, **DIP** |
| `Ch02.Refactor/Program.cs` | Composition Root — nơi duy nhất khởi tạo (`new`) các lớp cụ thể và demo 5 kịch bản | **DIP** |
| `Ch02.Refactor.Tests/` | `DomainTests.cs` (Domain `Club`, `Event`) & `PatternTests.cs` (4 Design Pattern) | xUnit **AAA** |

## Sơ đồ kiến trúc sau Refactor

```mermaid
classDiagram
    class IClubService
    class ClubService
    class IEventService
    class EventService
    class IReportService
    class ReportService

    class IClubRepository
    class InMemoryClubRepository
    class LoggingClubRepository {
        <<Decorator>>
    }

    class INotificationServiceFactory {
        <<Factory>>
    }
    class INotificationService
    class IReportStrategy {
        <<Strategy>>
    }
    class IEventObserver {
        <<Observer>>
    }
    class IAppLogger

    IClubService <|.. ClubService
    IEventService <|.. EventService
    IReportService <|.. ReportService

    IClubRepository <|.. InMemoryClubRepository
    IClubRepository <|.. LoggingClubRepository
    LoggingClubRepository o-- IClubRepository
    LoggingClubRepository --> IAppLogger

    ClubService --> IClubRepository
    ClubService --> INotificationService
    ClubService --> IAppLogger

    EventService --> IClubRepository
    EventService o-- IEventObserver

    ReportService --> IClubRepository
    ReportService ..> IReportStrategy
    INotificationServiceFactory ..> INotificationService
```

## Lệnh build, test và chạy

```bash
dotnet build Ch02.Refactor.sln
dotnet test Ch02.Refactor.sln
dotnet run --project Ch02.Refactor
```

## Mô tả Pull Request (What / Why / How to test)

- **What:** Refactor toàn bộ God class `ClubManager` trên nhánh `feature/solid-refactor` thành các lớp Domain, Repository, Service, Logger, Notification theo SOLID; cài đặt 4 pattern Factory, Decorator, Strategy, Observer; bổ sung `docs/solid-analysis.md` và bộ unit test xUnit AAA.
- **Why:** `ClubManager` trước đây vi phạm SRP, OCP, DIP, ISP (gộp validate, lưu trữ, ghi file `club-log.txt`, rẽ nhánh `if/else` theo email, in báo cáo trực tiếp), khó bảo trì và khó kiểm thử độc lập.
- **How to test:**
  1. Chạy `dotnet build Ch02.Refactor.sln` — xác nhận 0 lỗi, 0 cảnh báo.
  2. Chạy `dotnet test Ch02.Refactor.sln` — xác nhận toàn bộ unit test Domain và Pattern đều pass (0 skipped).
  3. Chạy `dotnet run --project Ch02.Refactor` — xác nhận đầy đủ 5 khối demo: tạo CLB & Decorator log, Observer khi tạo sự kiện, Strategy Console/CSV, Factory 3 kênh thông báo, và kiểm tra validate Domain.
