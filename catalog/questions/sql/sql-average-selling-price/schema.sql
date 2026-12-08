CREATE TABLE stall_items (
  item_code  TEXT PRIMARY KEY,
  item_name  TEXT NOT NULL UNIQUE
);

CREATE TABLE stall_prices (
  item_code   TEXT NOT NULL REFERENCES stall_items (item_code),
  valid_from  TEXT NOT NULL,   -- first day the price applies, 'YYYY-MM-DD', inclusive
  valid_to    TEXT NOT NULL,   -- last day the price applies, 'YYYY-MM-DD', inclusive
  unit_price  REAL NOT NULL,   -- pounds per unit during this period
  PRIMARY KEY (item_code, valid_from)
);

CREATE TABLE stall_sales (
  sale_id    INTEGER PRIMARY KEY,
  item_code  TEXT NOT NULL REFERENCES stall_items (item_code),
  sold_on    TEXT NOT NULL,     -- day of the sale, 'YYYY-MM-DD'
  units      INTEGER NOT NULL   -- units sold in this sale, at least 1
);
