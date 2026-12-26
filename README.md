# Bài tập Chương 5 — Authentication và Security: JWT + QR Check-in

Hoàn thiện cấu trúc 4 lớp (`EduHub.Domain`, `EduHub.Application`, `EduHub.Infrastructure`, `EduHub.API`) cùng bộ unit test `EduHub.Tests` với đầy đủ các yêu cầu bảo mật: Argon2id, JWT access + refresh token rotation, ASP.NET Core Identity, Authorization Policies, QR check-in HMAC-SHA256, CORS và HTTPS.

## Cách chạy

```bash
docker compose up -d postgres            # PostgreSQL 16, DB "eduhub", mật khẩu mặc định "secret"
dotnet user-secrets set "JwtSettings:Secret" "chuoi-ngau-nhien-it-nhat-32-ky-tu-abcdef" --project EduHub.API
dotnet build
dotnet test
dotnet run --project EduHub.API          # mở /swagger
```

Có thể thay user-secrets bằng biến môi trường `JwtSettings__Secret` (xem `.env.example`). Không commit secret thật.

Tài khoản mẫu được seed khi khởi động:
- `admin@eduhub.local` / `Admin@123` (vai trò `Admin`)
- `member@eduhub.local` / `Member@123` (vai trò `Member`)
- `organizer@eduhub.local` / `Organizer@123` (vai trò `Member` + claim `permission = qr.issue`)

## Các endpoint chính

| Method | URL | Quyền |
|---|---|---|
| POST | `/api/auth/register` | Công khai; Identity kiểm tra mật khẩu (>= 8 ký tự, chữ hoa, chữ số) & trùng email |
| POST | `/api/auth/login` | Công khai -> `{ accessToken, refreshToken, expiresIn, tokenType }` |
| POST | `/api/auth/refresh` | Công khai -> xoay vòng refresh token, phát cặp token mới |
| POST | `/api/auth/logout` | Thu hồi refresh token (204) |
| GET | `/api/auth/me` | Đăng nhập; trả thông tin claim từ access token |
| GET | `/api/clubs`, `/api/events` | Đăng nhập (thiếu token: 401) |
| POST/DELETE | `/api/clubs`, DELETE `/api/events/{id}` | Policy `AdminOnly` (Member: 403) |
| POST | `/api/events/{id}/register` | Đăng nhập |
| POST | `/api/events/{id}/generate-qr` | Policy `CanIssueQr` (`Admin` hoặc claim `permission = qr.issue`) |
| POST | `/api/events/{id}/checkin` | Đăng nhập; xác thực chữ ký HMAC-SHA256, hạn 15 phút, đúng sự kiện, đã đăng ký và chống check-in trùng |
