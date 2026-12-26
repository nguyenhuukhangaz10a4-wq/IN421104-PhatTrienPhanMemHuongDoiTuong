# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database

Hoàn thiện bài tập Chương 4 (HĐ1.3) theo kiến trúc **Clean Architecture 4 lớp** kết hợp **EF Core + PostgreSQL**, **Repository & Unit of Work**, **CRUD + DTO + Validation + Phân trang**, **Registration API**, **báo cáo Dapper**, **ProblemDetails (RFC 9457)** và **Serilog**.

## Cấu trúc dự án

```text
EduHub.Domain/          Entities (Member, Club, Event, Registration) + interface repository + IUnitOfWork
EduHub.Application/     ClubService, EventService, Query/Command Handler, DTO + mapping, PagedResult, AppException, IEventReportQuery
EduHub.Infrastructure/  EduHubDbContext (Fluent API + SeedAsync), Migrations (Init), EF Repositories, EfUnitOfWork, DapperEventReportQuery
EduHub.API/             Controllers, Requests (DataAnnotations + FutureDateAttribute), GlobalExceptionHandler, Serilog, Program.cs
EduHub.Tests/           Unit & Integration Tests (xUnit + Moq + SQLite in-memory)
```

## Các nhiệm vụ đã hoàn thành

| Nhiệm vụ | Nội dung đã cài đặt | Tệp chính |
|---|---|---|
| 1. EF Core, PostgreSQL, migration, seeding | Cấu hình Fluent API cho 4 bảng (`members`, `clubs`, `events`, `registrations`), ràng buộc độ dài, `Capacity` mặc định 100, khóa ngoại Cascade, Unique Index (`StudentId`, `Email`, `(MemberId, EventId)`), `SeedAsync` idempotent (3 club, 2 event, 3 member), `AddDbContext(UseNpgsql)`, tự động `MigrateAsync` + `SeedAsync`, tạo migration `Init` | `EduHubDbContext.cs`, `Migrations/*_Init.cs`, `Program.cs` |
| 2. Repository và Unit of Work | `EfUnitOfWork` bọc `DbContext.SaveChangesAsync`, truy vấn `SearchAsync` không tracking (`filter -> order -> skip/take`), đăng ký DI `Scoped` | `EfUnitOfWork.cs`, `EfClubRepository.cs`, `EfEventRepository.cs`, `Program.cs` |
| 3. CRUD, DTO, validation, phân trang | `ClubService.SearchAsync`, `GetEventsQueryHandler`, `EventService.CreateAsync` / `UpdateAsync` (kiểm tra club tồn tại, sức chứa mới >= số người đang đăng ký, lưu UTC), DataAnnotations + `[FutureDate]` cho `CreateEventRequest` / `UpdateEventRequest` | `ClubService.cs`, `EventService.cs`, `GetEventsQuery.cs`, `Requests.cs` |
| 4. Registration API | `EfRegistrationRepository` (`CountActiveByEventIdAsync`, `ExistsAsync`, `GetByEventAsync` join `Member`), `RegisterForEventCommandHandler` (kiểm tra lần lượt 404/404/409/400), `CancelRegistrationCommandHandler` (đổi `Status = "Cancelled"`), bộ test Moq | `EfRegistrationRepository.cs`, `RegisterForEventCommand.cs`, `RegistrationQueries.cs`, `RegisterForEventTests.cs` |
| 5. Dapper cho báo cáo | Truy vấn SQL thuần tham số hóa `@minRegistered` (`JOIN clubs`, `LEFT JOIN registrations` bỏ `Cancelled`, `GROUP BY`, `HAVING`, `ORDER BY Registered DESC`) qua kết nối của `DbContext` | `DapperEventReportQuery.cs` |
| 6. ProblemDetails và Serilog | `GlobalExceptionHandler` ánh xạ `NotFoundException` (404), `ConflictException` (409), `BusinessRuleException` (400), lỗi khác (500, ẩn `ex.Message` ngoài Development) sang `application/problem+json` có `traceId`; cấu hình Serilog console có cấu trúc và `UseSerilogRequestLogging()` | `GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json` |

## Ghi chú thiết kế

### 1. Vì sao dự án có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?

- `IEventRepository`, `IClubRepository`, `IRegistrationRepository` gắn với từng aggregate có các truy vấn nghiệp vụ đặc thù (ví dụ lọc theo `clubId` + tìm kiếm + phân trang trên SQL, đếm đăng ký đang hoạt động, join `Registration` với `Member`). Việc tách interface theo đúng nhu cầu giúp lớp `Application` độc lập với EF Core và dễ mock khi viết unit test.
- Trong phạm vi bài toán hiện tại, `Member` chỉ được kiểm tra tồn tại và đọc kèm khi xem danh sách đăng ký — cả hai đều thuộc luồng nghiệp vụ của `Registration` nên đã đặt gọn trong `IRegistrationRepository`; tạo thêm `IMemberRepository` sẽ dư thừa và không có nghiệp vụ riêng.
- Generic `IRepository<T>` chỉ bọc lại `DbSet<T>` (vốn đã là một generic repository của EF Core), khiến truy vấn phức tạp trở nên gượng gạo hoặc dễ làm rò rỉ `IQueryable` lên lớp `Application`.

### 2. `IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work?

- **Một lý do nên giữ:** Che giấu sự phụ thuộc vào EF Core (`DbContext`) khỏi lớp `Application` theo Clean Architecture; các command handler chỉ phụ thuộc interface `IUnitOfWork` nên dễ viết unit test với Moq để kiểm chứng `SaveChangesAsync` được gọi đúng một lần khi thành công và không bị gọi khi có lỗi nghiệp vụ.
- **Một lý do có thể bỏ:** `DbContext` bản thân đã triển khai mẫu Unit of Work và Identity Map rất đầy đủ; với các ứng dụng CRUD nhỏ không cần tách rời hoàn toàn EF Core khỏi tầng Application, việc thêm `IUnitOfWork` chỉ là một lớp bọc mỏng làm tăng thêm mã nguồn và tệp cần duy trì.

## Lệnh build, test và chạy

```bash
# Khởi động PostgreSQL 16 (dùng DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
docker compose up -d

# Build và chạy toàn bộ test (xUnit + Moq + SQLite in-memory, không cần Postgres thật)
dotnet build EduHub.sln
dotnet test EduHub.sln

# Chạy API (tự áp migration Init và seed dữ liệu mẫu ở môi trường Development)
dotnet run --project EduHub.API --urls http://localhost:5000
# Swagger UI: http://localhost:5000/swagger
```

## Mô tả Pull Request (What / Why / How to test)

- **What:** Hoàn thiện toàn bộ 6 nhiệm vụ Chương 4: cấu hình EF Core Fluent API + migration `Init` + `SeedAsync`, EF Core repositories & `EfUnitOfWork`, CRUD/validation/phân trang cho `Club` và `Event`, API đăng ký & hủy đăng ký sự kiện, báo cáo tổng hợp bằng Dapper, xử lý lỗi toàn cục `ProblemDetails` (RFC 9457) và ghi log có cấu trúc bằng Serilog, kèm bộ unit & integration test đầy đủ.
- **Why:** Đưa hệ thống EduHub từ lưu trữ trong bộ nhớ sang cơ sở dữ liệu quan hệ PostgreSQL với thiết kế sạch, tách biệt đường ghi (EF Core + Repository/UoW) và đường đọc báo cáo (Dapper), chuẩn hóa phản hồi lỗi và khả năng quan sát qua log có cấu trúc.
- **How to test:**
  1. Chạy `dotnet build EduHub.sln` — xác nhận 0 lỗi, 0 cảnh báo.
  2. Chạy `dotnet test EduHub.sln` — xác nhận toàn bộ test pass (Domain, Application Moq, EF Repository + Seed, Dapper Report, GlobalExceptionHandler, Request Validation).
  3. Chạy `docker compose up -d` và `dotnet run --project EduHub.API --urls http://localhost:5000`, truy cập `http://localhost:5000/swagger` để kiểm thử các endpoint `clubs`, `events`, `registrations` (`201`/`409`/`400`/`204`) và `GET /api/reports/events`.
