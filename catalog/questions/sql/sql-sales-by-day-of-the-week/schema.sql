CREATE TABLE catalog_items (
  item_id  INTEGER PRIMARY KEY,
  category TEXT NOT NULL   -- the category the item is filed under
);

CREATE TABLE shop_orders (
  order_id   INTEGER PRIMARY KEY,
  item_id    INTEGER NOT NULL,  -- the catalog item ordered
  ordered_on TEXT NOT NULL,     -- day of the order, 'YYYY-MM-DD'
  quantity   INTEGER NOT NULL   -- units ordered on this line
);
