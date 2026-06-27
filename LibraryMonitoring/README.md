# ActivityMonitoring — Система учёта библиотеки

Производственная практика, ПМ.01 «Разработка модулей программного обеспечения для компьютерных систем».
Backend-приложение на **C# / .NET 8 / ASP.NET Core Web API** с многослойной (чистой) архитектурой.

Базовая учебная система мониторинга активности адаптирована под предметную область
**№5 «Библиотека»**: вместо обобщённого события `ActivityEvent` используется
доменное событие `LoanEvent` (событие книговыдачи).

## Адаптация под предметную область

| Что | Значение |
|-----|----------|
| Сущность вместо `ActivityEvent` | `LoanEvent` (событие книговыдачи) |
| Новое поле модели | `BookTitle` (название книги), `string` |
| Типы событий (≥3) | `BookIssued` (выдача), `BookReturned` (возврат), `LoanExtended` (продление), `LoanOverdue` (просрочка) |
| Новый фильтр API | `GET /api/events?book=...` — фильтр по книге |
| Аналитика | популярные книги, распределение по типам, должники (просрочки), активные читатели |
| CSV-отчёт | добавлена колонка `BookTitle` |

## Архитектура (4 слоя)

```
ActivityMonitoring.Domain          # сущности (User, Role, VisitEvent), enum, правила
ActivityMonitoring.Application     # DTO, интерфейсы, бизнес-сервисы, аналитика
ActivityMonitoring.Infrastructure  # EF Core, DbContext, репозитории, JWT, генератор, CSV
ActivityMonitoring.Api             # REST API, контроллеры, Swagger, Program.cs
```

Направление зависимостей: `Api → Application`, `Api → Infrastructure`, `Infrastructure → Application/Domain`, `Application → Domain`. Domain ни от кого не зависит.

## Стек

- C#, .NET 8, ASP.NET Core Web API
- Entity Framework Core + SQLite (миграции)
- JWT-аутентификация, роли **Admin / Analyst / Operator**
- Repository + Service Layer, Dependency Injection
- Кэширование аналитики (IMemoryCache), логирование (ILogger)
- Генератор тестовой нагрузки, выгрузка CSV

## Запуск

Требуется .NET SDK 10 и инструмент EF Core CLI:

```bash
dotnet tool install --global dotnet-ef      # один раз, если не установлен
dotnet restore
dotnet build

# Создать миграцию и базу данных
dotnet ef migrations add InitialCreate -p src/ActivityMonitoring.Infrastructure -s src/ActivityMonitoring.Api
dotnet ef database update              -p src/ActivityMonitoring.Infrastructure -s src/ActivityMonitoring.Api

# Запустить API
dotnet run --project src/ActivityMonitoring.Api
```

Swagger откроется на `http://localhost:5080/swagger`.
Клиентская панель аналитики: `http://localhost:5080/index.html`.

> Приложение при старте само применяет миграции и наполняет БД ролями и пользователями.
> Если миграции ещё не созданы — сначала выполните две команды `dotnet ef` выше.

## Тестовые пользователи

| Логин | Пароль | Роль |
|-------|--------|------|
| admin | admin123 | Admin |
| analyst | analyst123 | Analyst |
| operator | operator123 | Operator |

## Карта API

| Метод | Endpoint | Роль | Назначение |
|-------|----------|------|------------|
| POST | /api/auth/login | все | вход, выдача JWT |
| POST | /api/events | Operator/Admin | создать отметку |
| GET | /api/events | Operator/Analyst/Admin | список (фильтр `group`, `type`, `userId`, даты) |
| GET | /api/events/{id} | Operator/Analyst/Admin | одна отметка |
| DELETE | /api/events/{id} | Admin | удалить |
| GET | /api/analytics/summary | Analyst/Admin | аналитика (кэш) |
| GET | /api/reports/events.csv | Analyst/Admin | CSV-отчёт |
| POST | /api/generate/events?count=500 | Admin | генератор нагрузки |

Готовые запросы для демонстрации — в файле `ActivityMonitoring.http`.

## Порядок демонстрации

1. Войти под `admin` → получить токен.
2. `POST /api/generate/events?count=500` → наполнить базу.
3. `POST /api/events` → создать отметку вручную.
4. `GET /api/events?book=Чистый код` → проверить фильтр по группе.
5. Войти под `analyst` → `GET /api/analytics/summary` и `GET /api/reports/events.csv`.
6. Открыть `index.html` → диаграмма по типам и таблица посещаемости по группам.
