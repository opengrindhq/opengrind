CREATE TABLE bakery_shifts (
  shift_id   INTEGER PRIMARY KEY,
  baker      TEXT NOT NULL,      -- name of the baker who works the shift
  starts_at  TEXT NOT NULL,      -- 'YYYY-MM-DD HH:MM:SS'
  ends_at    TEXT NOT NULL       -- 'YYYY-MM-DD HH:MM:SS', always after starts_at
);
