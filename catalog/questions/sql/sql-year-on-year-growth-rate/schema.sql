CREATE TABLE canteen_purchases (
  purchase_id  INTEGER PRIMARY KEY,
  item_name    TEXT NOT NULL,      -- the product bought; the same name means the same item
  bought_on    TEXT NOT NULL,      -- date of the purchase, 'YYYY-MM-DD'
  pounds_spent REAL NOT NULL       -- what the canteen paid, always above 0
);
