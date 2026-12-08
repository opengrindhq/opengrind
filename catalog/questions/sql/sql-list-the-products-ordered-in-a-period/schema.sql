CREATE TABLE nursery_products (
  product_id   INTEGER PRIMARY KEY,
  product_name TEXT NOT NULL
);

CREATE TABLE nursery_sales (
  sale_id    INTEGER PRIMARY KEY,
  product_id INTEGER NOT NULL,   -- the product sold; matches nursery_products.product_id
  sold_at    TEXT NOT NULL,      -- 'YYYY-MM-DD' or 'YYYY-MM-DD HH:MM:SS'
  units      INTEGER NOT NULL    -- units taken by this sale
);
