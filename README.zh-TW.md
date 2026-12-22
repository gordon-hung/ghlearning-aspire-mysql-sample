# ghlearning-aspire-mysql-sample

[![.NET](https://github.com/gordon-hung/ghlearning-aspire-mysql-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-aspire-mysql-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-aspire-mysql-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mysql-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mysql-sample)

[English](README.md) | **繁體中文**

這是一個 .NET Aspire 範例，透過 Aspire Pomelo MySQL Entity Framework Core 整合（`Aspire.Pomelo.EntityFrameworkCore.MySql`）將使用者資料存放在 **MySQL**。此整合會註冊 `DbContext`，並提供連線池、重試、健康檢查、記錄與遙測。Aspire app host 會啟動 MySQL 容器、執行 EF Core migration、建立兩個種子使用者，再啟動 Web API。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- Aspire 17（`Aspire.Hosting.MySql`、`Aspire.Pomelo.EntityFrameworkCore.MySql`）
- Entity Framework Core 9 搭配 Pomelo.EntityFrameworkCore.MySql 9.0.0（見下方說明）
- MediatR 12.5.0（最後一個 Apache-2.0 版本；MediatR 13 之後需商業授權）
- BCrypt.Net-Next 密碼雜湊
- xUnit、NSubstitute、EF Core InMemory 與 `WebApplicationFactory`

> **為什麼是 EF Core 9？** Pomelo.EntityFrameworkCore.MySql 最新版 9.0.0 只支援 EF Core `[9.0.0, 9.0.999]`，而 `Aspire.Pomelo.EntityFrameworkCore.MySql` 17 依賴它。因此專案目標為 .NET 11，EF Core 套件則維持在最新的 9.0.x。

## 專案結構

| 專案 | 職責 |
|---|---|
| `Aspire.MySQLSample.AppHost` | Aspire app host。加入 `mysql` 伺服器與 `mysqldb` 資料庫，並以 `AddDotnetProject` 加入 migration、seeding 與 RESTful 專案。 |
| `Aspire.MySQLSample.ServiceDefaults` | 共用的 Aspire 預設：OpenTelemetry、健康檢查、服務探索與韌性。 |
| `Aspire.MySQLSample.MigrationEntry` | `MySqlContext`、`users` 實體設定與 EF Core migration。 |
| `Aspire.MySQLSample.AppDataMigration` | 啟動時套用 migration。App host 會等它的 `/health` 回應後才啟動 seeding，seeding 健康後才啟動 RESTful，確保不會在尚未 migration 的 schema 上執行。 |
| `Aspire.MySQLSample.AppDataSeeding` | 啟動時建立使用者 `gordon.hung` 與 `andy.lin`。 |
| `Aspire.MySQLSample.AppRESTful` | Web API。`UsersController` 送出 MediatR 請求。 |
| `Aspire.MySQLSample.Core` | 應用層：MediatR handler 以及 repository、雜湊、id 產生器抽象。 |
| `Aspire.MySQLSample.Repositories` | EF Core `UserRepository`、BCrypt `PasswordHasher` 與 36 進位 `UserIdGenerator`。 |
| `Aspire.MySQLSample.Core.UnitTest` / `Repositories.UnitTest` | 單元測試；repository 測試使用 EF Core InMemory provider。 |
| `Aspire.MySQLSample.IntegrationTest` | 以 `WebApplicationFactory` 與模擬的 `IMediator` 進行程序內 API 測試，不需要 MySQL 伺服器。 |
| `Aspire.MySQLSample.AppData.UnitTest` | 以模擬的 migrator 與 `IUserRepository` 測試 migration 與 seeding 應用程式的啟動流程，不需要 MySQL 伺服器。 |

## API

| 路由 | 說明 |
|---|---|
| `POST /api/users` | 新增使用者（`userName`、`password`），回傳新 id。 |
| `GET /api/users/{id}` | 依 id 取得使用者（找不到時回 204）。 |
| `GET /api/users/{username}/username` | 依使用者名稱取得使用者。 |
| `GET /info` | 主機資訊（migration 與 seeding 服務也有）。 |

## 開始使用

前置需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與容器執行環境（例如 Docker Desktop）。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Aspire.MySQLSample.AppHost
```

新增 migration（需要 `dotnet-ef` 工具；`MigrationsContextFactory` 會讀取 `ConnectionStrings:mysql`，例如透過環境變數 `ConnectionStrings__mysql` 設定）：

```bash
dotnet ef migrations add <Name> --project Aspire.MySQLSample.MigrationEntry
```

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
