# BookStore

Учебный backend-проект на ASP.NET Core 8 в стиле Clean Architecture.

Что внутри:
- управление книгами (CRUD);
- JWT-аутентификация и авторизация;
- Redis-кэш списка книг;
- публикация и потребление Kafka-событий;
- централизованная обработка ошибок;
- валидация входящих моделей через FluentValidation;
- структурированные логи через Serilog.

## Стек

- .NET 8 (C# 12, nullable enabled)
- ASP.NET Core Web API
- Entity Framework Core + PostgreSQL
- Redis
- Kafka (Confluent.Kafka)
- FluentValidation
- Serilog
- Docker Compose

## Структура решения

```text
BookStore.sln
├─ BookStore.API
├─ BookStore.Application
├─ BookStore.Core
├─ BookStore.DataAccess
└─ BookStore.Infrastructure
```

Роли слоев:
- `BookStore.Core` — доменные модели, абстракции, exceptions, events, options.
- `BookStore.Application` — use-cases и бизнес-логика (`BooksService`, `AuthService`, `JwtProvider`).
- `BookStore.DataAccess` — EF Core, DbContext, entity configurations, repositories, Redis cache service.
- `BookStore.Infrastructure` — Kafka publisher и инфраструктурные DI-расширения.
- `BookStore.API` — контроллеры, middleware, validators, composition root.

## Быстрый старт (Docker)

Требования:
- Docker Desktop с включенным Compose.

1. Создать локальный `.env`:

```powershell
copy .env.example .env
```

2. Заполнить секреты в `.env`:
- `POSTGRES_PASSWORD`
- `JWT_SECRET_KEY`

3. Запуск всего окружения:

```powershell
docker compose up -d --build
```

4. Проверка API:
- Swagger: `http://localhost:8080/swagger`

5. Остановка:

```powershell
docker compose down
```

6. Остановка с удалением данных PostgreSQL:

```powershell
docker compose down -v
```

`compose.yaml` поднимает сервисы:
- `postgres`
- `redis`
- `zookeeper`
- `kafka`
- `bookstore.api`

## Локальный запуск без контейнера API

1. Поднять зависимости:

```powershell
docker compose up -d postgres redis zookeeper kafka
```

2. Запустить API из корня решения:

```powershell
dotnet run --project BookStore.API
```

По умолчанию настройки берутся из:
- `BookStore.API/appsettings.json`
- `BookStore.API/appsettings.Development.json`

Перед локальным запуском API задай переменные окружения для секретов:

```powershell
$env:ConnectionStrings__BookStoreDbContext="Host=localhost;Port=5432;Database=bookstore_db;Username=postgres;Password=<your_password>"
$env:Jwt__SecretKey="<your_jwt_secret_key_min_32_chars>"
```

## Конфигурация

Основные секции в `BookStore.API/appsettings.json`:

- `ConnectionStrings:BookStoreDbContext`
- `Redis:ConnectionString`
- `Jwt:{SecretKey,Issuer,Audience,ExpiresMinutes}`
- `Kafka:{BootstrapServers,BookCreatedTopic,BookDeletedTopic}`

В репозитории секреты хранятся как плейсхолдеры.
Реальные значения передаются только через переменные окружения или локальный `.env` (файл `.env` игнорируется Git).

Для Docker API использует:
- PostgreSQL: `postgres:5432`
- Redis: `redis:6379`
- Kafka: `kafka:29092`

## API

Базовый путь: `/api`

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`

Оба endpoint возвращают:

```json
{
  "token": "jwt-token"
}
```

### Books

- `GET /api/books` — публичный (`AllowAnonymous`)
- `POST /api/books` — требует Bearer token
- `PUT /api/books/{id}` — требует Bearer token
- `DELETE /api/books/{id}` — требует Bearer token

Тело для создания/обновления книги:

```json
{
  "title": "Clean Architecture",
  "description": "Book description",
  "price": 35.5
}
```

## Валидация

Подключена автоматическая валидация через FluentValidation:

- `BooksRequestValidator`
- `RegisterRequestValidator`
- `LoginRequestValidator`

При невалидном запросе API возвращает `400 ValidationProblemDetails`.

## Ошибки и middleware

В `BookStore.API/Middleware`:

- `ExceptionHandlingMiddleware`
  - `NotFoundException` -> `404`
  - `ValidationException` -> `400`
  - прочие исключения -> `500`
- `RequestLoggingMiddleware`
  - лог формата `HTTP {Method} {Path} responded {StatusCode} in {Elapsed}ms`

Все необработанные исключения проходят через единый middleware.

## Логирование

Serilog настроен в `Program.cs`:

- Console sink
- File sink: `logs/bookstore-.log` (rolling daily, хранение 7 файлов)
- Enrichers: environment name, thread id
- Уровни:
  - default: Information
  - Microsoft: Warning
  - EF Core: Warning

## Redis-кэш

В `BooksService` реализован кэш списка книг:

- ключ: `books:all`
- TTL: 5 минут
- invalidation после `Create/Update/Delete`

## Kafka-события

Публикация:
- `BookCreatedEvent` -> topic `book-created`
- `BookDeletedEvent` -> topic `book-deleted`

Потребление:
- `BookEventsConsumerService` читает оба топика
- `group.id = bookstore-consumer-group`
- `auto.offset.reset = earliest`

## Миграции EF Core

Миграции расположены в `BookStore.DataAccess/Migrations`.
При старте приложения миграции применяются автоматически.

Ручные команды (при необходимости):

```powershell
dotnet ef migrations add <MigrationName> --project BookStore.DataAccess --startup-project BookStore.API
dotnet ef database update --project BookStore.DataAccess --startup-project BookStore.API
```

## Полезные команды

Сборка решения:

```powershell
dotnet build BookStore.sln
```

Логи API в Docker:

```powershell
docker compose logs -f bookstore.api
```

Логи Kafka:

```powershell
docker compose logs -f kafka
```
