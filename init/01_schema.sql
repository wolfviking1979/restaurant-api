-- 01_schema.sql
-- Схема БД ИС «Ресторан» (PostgreSQL 16)

CREATE TABLE IF NOT EXISTS tables (
    id          SERIAL PRIMARY KEY,
    number      INT NOT NULL UNIQUE,
    seats       INT NOT NULL CHECK (seats > 0),
    zone        VARCHAR(50),
    status      VARCHAR(20) NOT NULL DEFAULT 'free'
);

CREATE TABLE IF NOT EXISTS reservations (
    id            SERIAL PRIMARY KEY,
    table_id      INT NOT NULL REFERENCES tables(id) ON DELETE RESTRICT,
    guest_name    VARCHAR(100) NOT NULL,
    phone         VARCHAR(20),
    datetime      TIMESTAMP NOT NULL,
    guests_count  INT NOT NULL CHECK (guests_count > 0),
    deposit       NUMERIC(10,2) DEFAULT 0,
    status        VARCHAR(20) NOT NULL DEFAULT 'new'
);

CREATE TABLE IF NOT EXISTS menu_categories (
    id    SERIAL PRIMARY KEY,
    name  VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS menu_items (
    id            SERIAL PRIMARY KEY,
    category_id   INT NOT NULL REFERENCES menu_categories(id) ON DELETE RESTRICT,
    name          VARCHAR(150) NOT NULL,
    price         NUMERIC(10,2) NOT NULL CHECK (price >= 0),
    cost          NUMERIC(10,2) DEFAULT 0,
    is_stop_list  BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS ingredients (
    id    SERIAL PRIMARY KEY,
    name  VARCHAR(150) NOT NULL UNIQUE,
    unit  VARCHAR(20) NOT NULL
);

CREATE TABLE IF NOT EXISTS tech_cards (
    id             SERIAL PRIMARY KEY,
    item_id        INT NOT NULL REFERENCES menu_items(id) ON DELETE CASCADE,
    ingredient_id  INT NOT NULL REFERENCES ingredients(id) ON DELETE RESTRICT,
    qty            NUMERIC(10,3) NOT NULL CHECK (qty > 0)
);

CREATE TABLE IF NOT EXISTS orders (
    id              SERIAL PRIMARY KEY,
    reservation_id  INT REFERENCES reservations(id) ON DELETE SET NULL,
    table_id        INT REFERENCES tables(id) ON DELETE SET NULL,
    channel         VARCHAR(20) NOT NULL DEFAULT 'hall',
    status          VARCHAR(20) NOT NULL DEFAULT 'open',
    created_at      TIMESTAMP NOT NULL DEFAULT NOW(),
    closed_at       TIMESTAMP
);

CREATE TABLE IF NOT EXISTS order_items (
    id            SERIAL PRIMARY KEY,
    order_id      INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    menu_item_id  INT NOT NULL REFERENCES menu_items(id) ON DELETE RESTRICT,
    qty           INT NOT NULL CHECK (qty > 0),
    price         NUMERIC(10,2) NOT NULL,
    modifiers     VARCHAR(255),
    comment       VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS kitchen_tickets (
    id        SERIAL PRIMARY KEY,
    order_id  INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    status    VARCHAR(20) NOT NULL DEFAULT 'accepted',
    sent_at   TIMESTAMP NOT NULL DEFAULT NOW(),
    ready_at  TIMESTAMP
);

CREATE TABLE IF NOT EXISTS stock (
    id             SERIAL PRIMARY KEY,
    ingredient_id  INT NOT NULL REFERENCES ingredients(id) ON DELETE RESTRICT,
    qty            NUMERIC(10,3) NOT NULL DEFAULT 0,
    unit           VARCHAR(20) NOT NULL,
    expiry_date    DATE,
    batch          VARCHAR(50)
);

CREATE TABLE IF NOT EXISTS writeoffs (
    id             SERIAL PRIMARY KEY,
    order_id       INT REFERENCES orders(id) ON DELETE SET NULL,
    ingredient_id  INT NOT NULL REFERENCES ingredients(id) ON DELETE RESTRICT,
    qty            NUMERIC(10,3) NOT NULL CHECK (qty > 0),
    reason         VARCHAR(50) NOT NULL,
    date           DATE NOT NULL DEFAULT CURRENT_DATE
);

CREATE TABLE IF NOT EXISTS payments (
    id                 SERIAL PRIMARY KEY,
    order_id           INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    method             VARCHAR(20) NOT NULL,
    amount             NUMERIC(10,2) NOT NULL,
    fiscal_receipt_no  VARCHAR(50)
);

CREATE INDEX IF NOT EXISTS idx_reservations_datetime ON reservations(datetime);
CREATE INDEX IF NOT EXISTS idx_orders_created_at ON orders(created_at);
CREATE INDEX IF NOT EXISTS idx_order_items_order_id ON order_items(order_id);
CREATE INDEX IF NOT EXISTS idx_stock_expiry ON stock(expiry_date);