CREATE TABLE warehouse (
  total_area INTEGER NOT NULL  -- whole square metres of floor; exactly one row
);

CREATE TABLE item_types (
  item_id    INTEGER PRIMARY KEY,
  item_name  TEXT NOT NULL,
  category   TEXT NOT NULL,      -- 'prime' or 'non-prime'
  unit_area  INTEGER NOT NULL    -- floor area one item takes; at least 1
);
