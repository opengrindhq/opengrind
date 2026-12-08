CREATE TABLE customers (
  customer_id INTEGER PRIMARY KEY,
  first_name  TEXT NOT NULL,
  joined_on   TEXT NOT NULL             -- 'YYYY-MM-DD'
);

CREATE TABLE orders (
  order_id    INTEGER PRIMARY KEY,
  customer_id INTEGER NOT NULL,         -- the customer who placed the order
  ordered_on  TEXT NOT NULL             -- 'YYYY-MM-DD'
);
