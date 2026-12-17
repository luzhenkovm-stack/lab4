# ClinicBilling — Оптимизация проекта и модульные тесты (Лабораторная работа № 4)

Проект реализует логику расчёта стоимости медицинских услуг, учёта полисов (ОМС / ДМС / без полиса) и проведения платежей для медицинской информационной системы на **C# (.NET 8)**.

## Структура репозитория

- `ClinicBilling.sln` — файл решения (.NET Solution).
- `ClinicBilling.Core/` — библиотека основной бизнес-логики:
  - `Models/PatientOrder.cs` — модели заказа, полиса и чека.
  - `Interfaces/IInterfaces.cs` — интерфейсы зависимостей (`IInsuranceCalculator`, `IPaymentGateway`, `IOrderRepository`).
  - `Validation/OrderValidator.cs` — проверка входных данных и генерация исключений.
  - `Services/InsuranceCalculator.cs` — расчёт страхового покрытия.
  - `Services/BillingService.cs` — основной сервис расчёта и оплаты заказа.
- `ClinicBilling.Tests/` — модульные тесты на **xUnit** с использованием **Moq** (`BillingTests.cs`).
- `.github/workflows/dotnet-ci.yml` — автоматическая сборка, запуск тестов и контроль 100% покрытия кода через Coverlet при каждом `push` и `pull_request`.

## Запуск тестов и проверка покрытия

```bash
dotnet test ClinicBilling.sln --collect:"XPlat Code Coverage"
```
