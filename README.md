# Lab3_ApiTests

Лабораторна робота №3: автоматизоване тестування Web API на мові C# із використанням **RestSharp**, **SpecFlow (BDD / Gherkin)** та **NUnit**.

## Тестовані сервіси
1. **Restful-Booker** (`https://restful-booker.herokuapp.com/`) — тестування CRUD-операцій (`POST`, `GET`, `PUT`, `PATCH`, `DELETE`), аутентифікації та захисту від неавторизованих змін.
2. **Cataas API** (`https://cataas.com/`) — тестування публічного API (отримання JSON-метаданих котів, випадкового запису, списку тегів та фільтрації за тегами).

## Структура проєкту
- `Clients/` — HTTP-клієнти на базі `RestClient` (`BookerApiClient.cs`, `CataasApiClient.cs`).
- `Config/` — налаштування базових URL та облікових даних (`ApiSettings.cs`).
- `Features/` — сценарії поведінки мовою Gherkin (`BookingCrud.feature`, `Cataas.feature`).
- `Hooks/` — очищення середовища після сценаріїв через `[AfterScenario("booker")]` (`BookerHooks.cs`).
- `Models/` — DTO-моделі для серіалізації JSON (`AuthModels.cs`, `Booking.cs`, `BookingResponses.cs`, `Cat.cs`).
- `StepDefinitions/` — реалізація кроків Gherkin (`BookingSteps.cs`, `CataasSteps.cs`, `CommonSteps.cs`).
- `Support/` — спільний контекст для передачі даних між кроками (`BookerContext.cs`, `BookingTestData.cs`, `CataasContext.cs`, `ResponseContext.cs`).

## Результати
Усі 16 тестових сценаріїв (11 для `BookingCRUDFeature` та 5 для `CataasAPIFeature`) успішно пройшли перевірку у **Test Explorer**.
