# checkin-iam

Hệ thống đăng nhập của điểm danh, tách từ `Wms\iam` (Skoruba IdentityServer4 Admin, .NET 6, PostgreSQL, Redis). Đã bỏ phần quản lý tổ chức (`ams`) và gateway.

| Thành phần | Thư mục | Cổng trên máy |
|---|---|---|
| Đăng nhập (STS) | `src/IAM.STS.Identity` | 7000 |
| Trang quản trị IAM | `src/IAM.Admin` | 7001 |
| API quản trị | `src/IAM.Admin.Api` | 7002 |

## Chạy trên máy

Cần .NET SDK, runtime ASP.NET Core 6.0 và Docker (cho Postgres, Redis).

```powershell
docker run -d --name checkin-postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=checkin -p 5432:5432 postgres:17-alpine
docker run -d --name checkin-redis -p 6379:6379 redis:7-alpine

# Một lần: tạo bảng, client và tài khoản quản trị
cd src\IAM.Admin
dotnet run -- /seed /migrateonly

# Máy chủ đăng nhập
cd ..\IAM.STS.Identity
dotnet run
```

Trang quản trị (khi cần): `dotnet run` trong `src\IAM.Admin`.

Tài khoản seed cho máy dev: `admin` / `123456aA@` (trong `src/IAM.Admin/identitydata.json`). Git Bash tự đổi `/seed` thành đường dẫn, nên chạy lệnh seed bằng PowerShell.

## Client được seed

| Client | Dùng cho |
|---|---|
| `checkin-web` | Giao diện điểm danh (tên đăng nhập / mật khẩu: grant `password` + `refresh_token`, không có client secret) |
| `checkin-api-swagger` | Đăng nhập trên Swagger của `checkin-api` |
| `checkin-api-service` | `checkin-api` gọi API tài khoản (`api/users/*`) |
| `AdminClientId`, `AdminClientId_api_swaggerui` | Trang quản trị IAM và Swagger của nó |

Seed chỉ thêm cái còn thiếu. Đổi tên miền hay mật khẩu sau lần seed đầu thì sửa trong trang quản trị IAM.

Database đã seed trước ngày 18/12/2026 thì `checkin-web` còn dùng `authorization_code`, giao diện sẽ không đăng nhập được. Đổi grant của client thành `password` trong trang quản trị IAM, hoặc chạy trên database `checkin_iam`:

```sql
UPDATE "ClientGrantTypes" SET "GrantType" = 'password'
WHERE "ClientId" = (SELECT "Id" FROM "Clients" WHERE "ClientId" = 'checkin-web') AND "GrantType" = 'authorization_code';
```

## Triển khai bằng Docker

Compose chạy cả Postgres (service `postgres`, dữ liệu ở volume `postgres-data`, kết nối từ ngoài vào qua cổng `DB_PUBLIC_PORT`, mặc định 5433): giữ `DB_HOST=postgres` và đặt `POSTGRES_PASSWORD`. Mật khẩu này chỉ được dùng khi volume còn trống. Database `checkin_iam` được tạo khi seed, database của API được tạo khi API khởi động. Trong mạng dùng chung không được có container nào khác cũng tên `postgres`.

```powershell
copy deploy\production.env.example deploy\production.env   # rồi điền giá trị thật
docker compose --env-file deploy/production.env up -d --build
```

Trước khi chạy thật:

- **Chứng chỉ ký token.** Đặt `deploy/certs/signing.pfx` và `IAM_USE_PFX=true`. Không có thì khóa ký chỉ là khóa tạm, mất khi tạo lại container. Tạo chứng chỉ tự ký:
  ```bash
  openssl req -x509 -newkey rsa:2048 -nodes -days 730 -subj "/CN=checkin-iam" -keyout key.pem -out cert.pem
  openssl pkcs12 -export -inkey key.pem -in cert.pem -out signing.pfx
  rm key.pem cert.pem
  ```
- **HTTPS.** Đặt cả ba cổng sau reverse proxy có HTTPS, và các `*_URL` là địa chỉ công khai đó.
- **Trang quản trị IAM** cần gọi được `IAM_PUBLIC_URL` từ trong container, nên không dùng được với địa chỉ `localhost`.

## Khác bản gốc

- Đăng nhập bằng tên đăng nhập (không bắt email); mật khẩu từ 8 ký tự.
- Tắt tự đăng ký và đăng nhập ngoài; SMTP để trống nên chưa có "quên mật khẩu".
- Thêm `POST api/users/set-password` cho quản trị viên của ứng dụng đặt lại mật khẩu (không áp dụng cho tài khoản quản trị IAM).
- Không mang theo mật khẩu, khóa bí mật hay cấu hình máy chủ của hệ thống cũ.

IdentityServer4 và .NET 6 đều đã hết hỗ trợ bảo mật. Nên lên kế hoạch thay (Duende IdentityServer, OpenIddict hoặc Keycloak) nếu hệ thống mở ra internet lâu dài.
