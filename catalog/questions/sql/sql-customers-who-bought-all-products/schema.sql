CREATE TABLE patrons (
  patron_id   INTEGER PRIMARY KEY,
  patron_name TEXT NOT NULL
);

CREATE TABLE cafe_items (
  item_code  TEXT PRIMARY KEY,   -- catalogue code such as 'C1'
  item_title TEXT NOT NULL
);

CREATE TABLE cafe_purchases (
  purchase_id INTEGER PRIMARY KEY,
  patron_id   INTEGER NOT NULL,  -- the patron who bought it
  item_code   TEXT NOT NULL,     -- may not be in cafe_items
  bought_on   TEXT NOT NULL      -- 'YYYY-MM-DD'
);
