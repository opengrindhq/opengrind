CREATE TABLE reading_circles (
  circle_name TEXT PRIMARY KEY   -- a circle the library offers; it may have no readers yet
);

CREATE TABLE circle_joins (
  join_id     INTEGER PRIMARY KEY,
  reader      TEXT NOT NULL,     -- name of the reader who joined
  circle_name TEXT NOT NULL      -- the circle joined; one row per reader and circle
);
