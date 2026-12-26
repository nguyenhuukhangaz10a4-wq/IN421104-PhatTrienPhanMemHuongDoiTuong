# Ch03 — Clean Architecture + REST API: EduHub Skeleton

Hoàn thiện bài tập Chương 3 theo kiến trúc **Clean Architecture 4 lớp** (Domain, Application, Infrastructure, API) kết hợp **REST API (Controller-based)**, **Swagger UI**, và **Unit Test lớp Application với Moq** trên `.NET 10`.

## Cấu trúc dự án

```text
EduHub.Domain/          Entity (Club, Member) + interface repository (không phụ thuộc lớp nào)
EduHub.Application/     Query & Command Handler của từng use case (phụ thuộc Domain)
EduHub.Infrastructure/  Repository lưu tạm trong bộ nhớ (phụ thuộc Application)
EduHub.API/             ClubsController, cấu hình DI, Swagger, Program.cs (phụ thuộc Application + Infrastructure)
EduHub.Tests/           5 unit test lớp Application bằng xUnit + Moq
```

## Các hạng mục đã hoàn thành (TODO 1–8 + Test thứ 5)

| TODO | Tệp | Nội dung đã cài đặt |
|---|---|---|
| 1a–1e | `EduHub.Infrastructure/Repositories/InMemoryClubRepository.cs` | 5 phương thức CRUD (`GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`) dùng danh sách `static` có `lock` đảm bảo an toàn đa luồng |
| 2 | `EduHub.Application/Clubs/GetClubsQuery.cs` | `GetClubsQueryHandler` gọi `_repository.GetAllAsync(ct)` |
| 3 | `EduHub.Application/Clubs/GetClubByIdQuery.cs` | `GetClubByIdQueryHandler` gọi `_repository.GetByIdAsync(query.Id, ct)`, trả `null` nếu không tồn tại |
| 4a–4d | `EduHub.Application/Clubs/CreateClubCommand.cs` | Kiểm tra tên không rỗng/khoảng trắng, độ dài tối đa 50 ký tự, tạo `Club` qua `Club.Create(...)`, lưu và trả về `Club` |
| 5 | `EduHub.Application/Clubs/DeleteClubCommand.cs` | `DeleteClubCommandHandler` gọi `_repository.DeleteAsync(command.Id, ct)` |
| 6a–6c | `EduHub.API/Program.cs` | Đăng ký DI `AddScoped` cho `IClubRepository`, `IMemberRepository` và 4 handler của `Club` |
| 7 | `EduHub.API/Program.cs` | Cấu hình Swagger `SwaggerDoc("v1", Title = "EduHub API")` |
| 8a–8i | `EduHub.API/Controllers/ClubsController.cs` | 4 endpoint REST (`GET /api/clubs`, `GET /api/clubs/{id}`, `POST /api/clubs`, `DELETE /api/clubs/{id}`) kèm mã trạng thái `200`, `201 + Location`, `204`, `400`, `404` |
| Test 5 | `EduHub.Tests/Clubs/GetClubByIdQueryTests.cs` | Bổ sung unit test `GetClubById_WhenIdExists_ReturnsCorrectClub` dùng Moq (giữ nguyên 4 test có sẵn) |

## Lệnh build, test và chạy

```bash
dotnet build EduHub.sln            # 0 lỗi, 0 cảnh báo
dotnet test EduHub.sln             # 5 passed
dotnet run --project EduHub.API    # http://localhost:5000/swagger
```

## Kiểm thử nhanh API (curl)

```bash
curl -i http://localhost:5000/api/clubs                                  # 200 []
curl -i -X POST http://localhost:5000/api/clubs \
     -H "Content-Type: application/json" \
     -d '{"name":"CLB Lập trình","description":"Học C# và .NET"}'        # 201 + Location
curl -i http://localhost:5000/api/clubs/{id}                             # 200 / 404
curl -i -X POST http://localhost:5000/api/clubs \
     -H "Content-Type: application/json" \
     -d '{"name":"","description":"x"}'                                  # 400 + {"message": ...}
curl -i -X DELETE http://localhost:5000/api/clubs/{id}                   # 204 / 404
```

## Mô tả Pull Request (What / Why / How to test)

- **What:** Hoàn thiện toàn bộ TODO 1–8 cho phân hệ quản lý `Club` trên nhánh `feature/ch03-skeleton` (InMemoryClubRepository, 4 Application handler, DI + Swagger trong `Program.cs`, 4 endpoint REST trong `ClubsController`) và bổ sung unit test thứ 5 cho `GetClubByIdQueryHandler` bằng Moq.
- **Why:** Tách biệt rõ trách nhiệm giữa 4 lớp theo Clean Architecture (Domain độc lập, Application chứa use case dễ test bằng mock, Infrastructure triển khai repository, API chỉ làm nhiệm vụ HTTP/status code) và cung cấp tài liệu tương tác qua Swagger UI.
- **How to test:**
  1. Chạy `dotnet build EduHub.sln` — xác nhận build thành công (0 lỗi, 0 cảnh báo).
  2. Chạy `dotnet test EduHub.sln` — xác nhận `5 passed, 0 failed` (4 test có sẵn giữ nguyên + 1 test mới).
  3. Chạy `dotnet run --project EduHub.API`, mở `http://localhost:5000/swagger` và thử các kịch bản `GET`, `POST` (hợp lệ -> `201`, tên rỗng/dài > 50 -> `400`), `GET/{id}` (`200`/`404`), `DELETE/{id}` (`204`/`404`).
