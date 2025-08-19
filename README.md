Управление складом
Реализованы справочники и работа с документами поступления товаров.

Технологии
-Backend: ASP.NET Core MVC (.NET 8)
-ORM: Entity Framework Core
-База данных: SQLite
-Frontend: Razor Pages + Bootstrap 5
-Миграции БД: EF Core Migrations

Установка и запуск
git clone https://github.com/Alihan1233/WarehouseTEST.git
cd WarehouseTEST

Применить миграции
dotnet ef database update

dotnet run

Структура проекта
Controllers/ — контроллеры для ресурсов, единиц измерения, поступлений
Models/ — модели базы данных
Views/ — Razor Views (HTML-шаблоны)
