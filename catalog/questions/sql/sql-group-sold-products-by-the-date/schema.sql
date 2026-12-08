CREATE TABLE stall_sales (
  sale_id  INTEGER PRIMARY KEY,
  sold_on  TEXT NOT NULL,   -- day of the sale, 'YYYY-MM-DD'; many sales can share a day
  product  TEXT NOT NULL    -- name of the item sold; the same item can sell many times
);
