CREATE TABLE canteen_tallies (
  pattern_id     INTEGER PRIMARY KEY,
  items_in_order INTEGER NOT NULL,   -- items in one order of this pattern; can be 0
  times_placed   INTEGER NOT NULL    -- how many orders had this pattern; at least 1
);
