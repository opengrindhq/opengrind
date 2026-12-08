CREATE TABLE crate_moves (
  move_id    INTEGER PRIMARY KEY,
  crate_code TEXT NOT NULL,      -- which crate was moved
  move_kind  TEXT NOT NULL,      -- 'bought' = the shop paid the collector; 'sold' = a customer paid the shop
  pounds     REAL NOT NULL       -- amount of this move, always positive
);
