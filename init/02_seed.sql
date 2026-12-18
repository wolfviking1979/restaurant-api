-- 02_seed.sql
-- Тестовые данные ИС «Ресторан»

-- Столики
INSERT INTO tables (number, seats, zone, status) VALUES
(1, 2, 'hall', 'free'),
(2, 2, 'hall', 'free'),
(3, 4, 'hall', 'free'),
(4, 4, 'hall', 'free'),
(5, 6, 'hall', 'free'),
(6, 6, 'vip', 'free'),
(7, 8, 'vip', 'free'),
(8, 2, 'terrace', 'free')
ON CONFLICT (number) DO NOTHING;

-- Категории меню
INSERT INTO menu_categories (name) VALUES
('Салаты'), ('Супы'), ('Горячее'), ('Десерты'), ('Напитки')
ON CONFLICT (name) DO NOTHING;

-- Блюда
INSERT INTO menu_items (category_id, name, price, cost, is_stop_list) VALUES
(1, 'Цезарь с курицей', 450, 180, false),
(1, 'Греческий салат', 380, 150, false),
(2, 'Борщ', 350, 120, false),
(2, 'Крем-суп грибной', 420, 160, false),
(3, 'Стейк рибай', 1500, 700, false),
(3, 'Паста карбонара', 650, 250, false),
(3, 'Куриная котлета с пюре', 550, 200, false),
(4, 'Тирамису', 400, 150, false),
(4, 'Чизкейк', 420, 160, false),
(5, 'Американо', 200, 40, false),
(5, 'Капучино', 250, 60, false),
(5, 'Чай зелёный', 180, 30, false);

-- Ингредиенты
INSERT INTO ingredients (name, unit) VALUES
('Куриное филе', 'кг'),
('Сыр пармезан', 'кг'),
('Сливки 33%', 'л'),
('Говядина рибай', 'кг'),
('Паста', 'кг'),
('Мука', 'кг'),
('Сахар', 'кг'),
('Кофе', 'кг'),
('Молоко', 'л'),
('Салат романо', 'кг')
ON CONFLICT (name) DO NOTHING;

-- Техкарты
INSERT INTO tech_cards (item_id, ingredient_id, qty) VALUES
(1, 1, 0.15),
(1, 2, 0.03),
(1, 10, 0.10),
(5, 4, 0.30),
(6, 5, 0.12),
(6, 3, 0.10);

-- Остатки
INSERT INTO stock (ingredient_id, qty, unit, expiry_date, batch) VALUES
(1, 5.0, 'кг', CURRENT_DATE + 3, 'B-001'),
(2, 2.0, 'кг', CURRENT_DATE + 14, 'B-002'),
(3, 4.0, 'л', CURRENT_DATE + 2, 'B-003'),
(4, 3.0, 'кг', CURRENT_DATE + 5, 'B-004'),
(5, 6.0, 'кг', CURRENT_DATE + 30, 'B-005'),
(6, 10.0, 'кг', CURRENT_DATE + 90, 'B-006'),
(7, 8.0, 'кг', CURRENT_DATE + 180, 'B-007'),
(8, 2.0, 'кг', CURRENT_DATE + 60, 'B-008'),
(9, 5.0, 'л', CURRENT_DATE + 2, 'B-009'),
(10, 3.0, 'кг', CURRENT_DATE + 1, 'B-010');