CREATE TABLE loaf_prices (
  loaf_id       INTEGER PRIMARY KEY,
  loaf_name     TEXT NOT NULL,
  price_harbour REAL,   -- price at the Harbour shop; NULL if not sold there
  price_hill    REAL,   -- price at the Hill shop; NULL if not sold there
  price_mill    REAL    -- price at the Mill shop; NULL if not sold there
);
