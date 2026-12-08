CREATE TABLE bakery_sales (
  sale_id    INTEGER PRIMARY KEY,
  item_id    INTEGER NOT NULL,   -- the item sold on this line
  sold_year  INTEGER NOT NULL,   -- calendar year of the sale
  units      INTEGER NOT NULL,   -- number of units on this line
  unit_price REAL NOT NULL       -- pounds per unit
);
