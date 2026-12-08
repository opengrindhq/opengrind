CREATE TABLE till_receipts (
  receipt_id  INTEGER PRIMARY KEY,
  customer_id INTEGER NOT NULL,   -- the customer who bought the item
  item        TEXT NOT NULL       -- 'sourdough', 'brioche' or 'croissant'
);
