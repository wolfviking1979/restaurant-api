# Restaurant.Api

**Информационная система «Ресторан: бронирование столиков, управление меню, заказы, склад»**

Учебный проект по профессиональному модулю **ПМ.05 Проектирование и разработка информационных систем**  
Специальность: 09.02.07 Информационные системы и программирование  
Обучающийся: Пережогин Юрий Евгеньевич, группа ОКИП-22310МО  
Период практики: 11.02.2027 – 03.03.2027

---

## Технологический стек

| Компонент | Технология |
|---|---|
| Язык | C# (.NET 9.0) |
| Фреймворк | ASP.NET Core Web API |
| ORM | SqlSugarCore 5.1.4.222 |
| БД | PostgreSQL 16 (Docker) |
| Драйвер БД | Npgsql 8.0.5 |
| Документация API | Swashbuckle.AspNetCore 9.0.6 (Swagger UI) |
| IDE | JetBrains Rider |

---

## Структура проекта
Restaurant.Api/
├── Controllers/
│ ├── ReservationsController.cs # Бронирование столиков
│ ├── MenuController.cs # Управление меню
│ ├── OrdersController.cs # Заказы + автосписание
│ └── StockController.cs # Склад, остатки, списания
├── Entities/
│ ├── Table.cs
│ ├── Reservation.cs
│ ├── MenuCategory.cs
│ ├── MenuItem.cs
│ ├── Ingredient.cs
│ ├── TechCard.cs
│ ├── Order.cs
│ ├── OrderItem.cs
│ ├── KitchenTicket.cs
│ ├── Stock.cs
│ ├── WriteOff.cs
│ └── Payment.cs
├── init/
│ ├── 01_schema.sql # Схема БД (12 таблиц)
│ └── 02_seed.sql # Тестовые данные
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Restaurant.Api.csproj
├── global.json
└── README.md

## Быстрый старт

### 1. Запуск PostgreSQL в Docker

```bash
docker run -d --name restaurant_db \
  -p 5432:5432 \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=RestaurantDb \
  postgres:16.2
```