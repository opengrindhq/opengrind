CREATE TABLE bakery_sales (
  sale_id  INTEGER PRIMARY KEY,
  buyer    TEXT NOT NULL,      -- customer name; the same text is the same customer
  sold_on  TEXT NOT NULL       -- day of the sale, 'YYYY-MM-DD'; never NULL
);
