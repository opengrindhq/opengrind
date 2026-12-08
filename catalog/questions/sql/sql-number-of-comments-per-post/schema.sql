CREATE TABLE submissions (
  record_id INTEGER PRIMARY KEY,  -- one row per record; a repeated record has its own row
  item_id   INTEGER NOT NULL,     -- identifies the item; repeated records share it
  parent_id INTEGER               -- NULL for a top-level post; otherwise the item_id it was written on
);
