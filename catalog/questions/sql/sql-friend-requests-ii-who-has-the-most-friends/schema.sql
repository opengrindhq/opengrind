CREATE TABLE seed_swaps (
  swap_id       INTEGER PRIMARY KEY,
  sender_name   TEXT NOT NULL,   -- member who gave seeds in this swap
  receiver_name TEXT NOT NULL    -- member who got seeds in this swap; never the same as sender_name
);
