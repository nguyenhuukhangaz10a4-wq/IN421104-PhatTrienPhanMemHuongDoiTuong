# EduHub — Chương 6: Testing, Docker và CI/CD

![CI](https://github.com/nguyenhuukhangaz10a4-wq/IN421104-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)

Dự án **EduHub Production-Ready** hoàn thiện đầy đủ 5 nhiệm vụ của Chương 6 (Testing, Docker và CI/CD), kế thừa nền tảng Chương 5 (JWT access/refresh token, Argon2id, ASP.NET Core Identity, phân quyền policy, QR check-in, rate limiting).

## Nội dung đã hoàn thiện

### Nhiệm vụ 1 — Unit test (`EduHub.Tests`, coverage >= 50%)
- [x] `EduHub.Tests/Clubs/CreateClubCommandTests.cs`
- [x] `EduHub.Tests/Events/CreateEventCommandTests.cs`
- [x] `EduHub.Tests/Events/CheckInTests.cs`
- [x] `EduHub.Tests/Registrations/RegisterForEventTests.cs`

### Nhiệm vụ 2 — Integration test
- [x] `EduHub.Tests/Integration/ClubsApiTests.cs`: kiểm thử `GET /api/clubs` (200/401), `POST /api/clubs` (201/403/400), `GET /api/clubs/{id}` không tồn tại (404), và `GET /healthz` (200).

### Nhiệm vụ 3 — Dockerfile
- [x] `EduHub.API/Dockerfile`: tối ưu thành multi-stage build (`sdk:10.0-alpine` -> `aspnet:10.0-alpine`), copy các file `.csproj` trước để tận dụng Docker layer cache.

### Nhiệm vụ 4 — Docker Compose
- [x] `docker-compose.yml`: đọc biến môi trường từ `.env` (`DB_PASSWORD`, `JwtSettings__Secret`), cấu hình `healthcheck` cho cả `api` (`/healthz`) và `postgres` (`pg_isready`), cùng `depends_on` với `condition: service_healthy`.

### Nhiệm vụ 5 — GitHub Actions
- [x] `.github/workflows/ci.yml`: pipeline `build-test` -> `push-image` (chỉ push image lên `ghcr.io` khi push lên nhánh `main` và toàn bộ test đạt).
- [x] Huy hiệu CI trên `README.md`.

## Chạy nhanh

### 1. Chạy Test & Code Coverage

```bash
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
```

Tạo báo cáo HTML (nếu đã cài `reportgenerator`):

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/html" -reporttypes:Html
```

### 2. Chạy API trực tiếp (EF Core InMemory)

```bash
# PowerShell
$env:JwtSettings__Secret="chuoi-ngau-nhien-it-nhat-32-ky-tu-abcdef"
dotnet run --project EduHub.API --urls http://localhost:5099
```

### 3. Chạy cả hệ thống với Docker Compose (API + PostgreSQL)

```bash
cp .env.example .env
docker compose up -d --build
curl http://localhost:8080/healthz
# Swagger: http://localhost:8080/swagger
```

Tài khoản mẫu (`DbSeeder`):
- Admin: `admin@eduhub.local` / `Admin@123`
- Member: `member@eduhub.local` / `Member@123`
- Organizer (`qr.issue`): `organizer@eduhub.local` / `Organizer@123`
