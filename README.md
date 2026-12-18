# Restaurant — ИС «Ресторан: бронирование столиков, управление меню, заказы, склад»

Учебный full-stack проект по профессиональному модулю **ПМ.05 Проектирование и разработка информационных систем**.  
Специальность: **09.02.07 Информационные системы и программирование**.  
Обучающийся: **Пережогин Юрий Евгеньевич**, группа **ОКИП-22310МО**.  
Период практики: **11.02.2027 – 03.03.2027**.

---

## Стек технологий

| Компонент | Технология |
|---|---|
| Backend | C# (.NET 9), ASP.NET Core Web API |
| ORM | SqlSugarCore 5.1.4.x |
| БД | PostgreSQL 16 (Docker) |
| Frontend | React + TypeScript + Vite |
| Документация API | Swashbuckle.AspNetCore 9.x (Swagger UI) |
| Контейнеризация | Docker + Docker Compose |
| IDE | JetBrains Rider |

---

## Структура репозитория
Restaurant/
├── docker-compose.yml # PostgreSQL + API + Client
├── init/ # SQL-скрипты для первого старта БД
│ ├── 01_schema.sql # 12 таблиц
│ └── 02_seed.sql # тестовые данные
├── Restaurant.Api/ # Backend (ASP.NET Core)
│ ├── Controllers/ # Reservations, Menu, Orders, Stock
│ ├── Entities/ # 12 сущностей SqlSugar
│ ├── Dockerfile
│ ├── Program.cs
│ └── appsettings.json
├── Restaurant.Client/ # Frontend (React + Vite)
│ ├── src/
│ │ ├── api/ # API-клиент
│ │ ├── pages/ # Брони, Меню, Заказы, Склад
│ │ └── components/ # Layout
│ ├── Dockerfile
│ ├── nginx.conf
│ └── vite.config.ts
├── Restaurant.sln
├── global.json
└── README.md

---

## Быстрый старт (Docker Compose)

```bash
git clone git@github.com:wolfviking1979/restaurant-api.git
cd restaurant-api
docker compose up -d --build
```
####После старта:

Сервис	URL
Frontend	http://localhost:5173
Backend (Swagger)	http://localhost:5276/swagger
PostgreSQL	localhost:5432 (postgres / postgres / RestaurantDb)
Остановка:
```bash
docker compose down
```

####Полный сброс (с удалением данных БД и повторным применением init/):

```bash
docker compose down -v
docker compose up -d
```

##Запуск без Docker (для отладки в Rider)
###1. PostgreSQL в Docker
```bash
docker run -d --name restaurant_db \
  -p 5432:5432 \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=RestaurantDb \
  postgres:16-alpine
```

###2. Применить схему и seed
```bash
Get-Content init\01_schema.sql | docker exec -i restaurant_db psql -U postgres -d RestaurantDb
Get-Content init\02_seed.sql | docker exec -i restaurant_db psql -U postgres -d RestaurantDb
```

###3. Backend
```bash
cd Restaurant.Api
dotnet run --launch-profile http
```
Swagger: http://localhost:5276/swagger

###4. Frontend
```bash
cd Restaurant.Client
npm install
npm run dev
```
UI: http://localhost:5173

##Эндпоинты API
###Reservations — бронирование
```
Метод	URL	Описание
GET	/api/Reservations	Список броней
GET	/api/Reservations/{id}	Бронь по id
POST	/api/Reservations	Создать бронь (проверка конфликта)
PUT	/api/Reservations/{id}	Обновить
DELETE	/api/Reservations/{id}	Отменить (статус cancelled)
```

###Menu — меню
```
Метод	URL	Описание
GET	/api/Menu	Список блюд
GET	/api/Menu/{id}	Блюдо по id
GET	/api/Menu/categories	Категории
POST	/api/Menu	Создать блюдо
PUT	/api/Menu/{id}	Обновить
DELETE	/api/Menu/{id}	Удалить
PUT	/api/Menu/{id}/stop-list	Переключить стоп-лист
```
###Orders — заказы
```
Метод	URL	Описание
GET	/api/Orders	Список заказов
GET	/api/Orders/{id}	Заказ с позициями
POST	/api/Orders	Создать заказ (+ кухонный тикет)
POST	/api/Orders/{id}/items	Добавить позицию (проверка стоп-листа и остатков)
POST	/api/Orders/{id}/close	Закрыть заказ с автосписанием
```
###Stock — склад
```
Метод	URL	Описание
GET	/api/Stock	Остатки
GET	/api/Stock/expiring	Истекающие (≤ 3 дней)
GET	/api/Stock/writeoffs	История списаний
POST	/api/Stock/writeoff	Ручное списание
```

##Ключевые алгоритмы
1. Проверка стоп-листа — при добавлении позиции в заказ проверяется MenuItems.is_stop_list; если true — 400 Bad Request.

2. Проверка остатков — по техкартам сверяется Stock.qty >= TechCards.qty × OrderItems.qty; при нехватке — 400.

3. Автосписание — при закрытии заказа продукты списываются с ближайших по сроку партий (Stock.expiry_date), создаются записи в WriteOffs (reason = «продажа»), формируется платёж в Payments.

4. Контроль сроков годности — GET /api/Stock/expiring возвращает партии с expiry_date <= сегодня + 3 дня.

5. Ручное списание — POST /api/Stock/writeoff с проверкой достаточности остатков.

##Схема БД (12 таблиц)
```
tables, reservations, menu_categories, menu_items, ingredients, tech_cards, orders, order_items, kitchen_tickets, stock, writeoffs, payments.
```

##Теги версий
```
Тег	Что зафиксировано
v1.0-backend	Backend v1: 4 контроллера, 12 таблиц, автосписание
v1.2-fullstack	Full-stack: Docker Compose, React UI, 4 модуля
```

##Автор
Пережогин Юрий Евгеньевич
Группа ОКИП-22310МО
Специальность 09.02.07 Информационные системы и программирование
Университет «Синергия», 2027