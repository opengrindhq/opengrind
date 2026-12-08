CREATE TABLE kiln_shop_events (
  event_id INTEGER PRIMARY KEY,
  visitor  TEXT NOT NULL,   -- name of the visitor
  step     TEXT NOT NULL,   -- 'view', 'cart' or 'buy'
  at       TEXT NOT NULL    -- when it happened, as a date and time text
);
