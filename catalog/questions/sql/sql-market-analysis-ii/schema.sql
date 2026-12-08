CREATE TABLE items (
  item_id INTEGER PRIMARY KEY,
  brand   TEXT NOT NULL            -- maker of the item
);

CREATE TABLE sellers (
  seller_id      INTEGER PRIMARY KEY,
  handle         TEXT NOT NULL,
  favorite_brand TEXT              -- brand the seller named as favorite; NULL if none
);

CREATE TABLE sales (
  sale_id   INTEGER NOT NULL UNIQUE,  -- unique across the table
  seller_id INTEGER NOT NULL,         -- who sold the item
  item_id   INTEGER NOT NULL,         -- the item sold; always a row of items
  sold_on   TEXT NOT NULL             -- 'YYYY-MM-DD'; several sales can share a day
);
