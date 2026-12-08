CREATE TABLE recitals (
  recital_id INTEGER PRIMARY KEY,
  piece      TEXT NOT NULL,      -- title of the piece performed; listed at most once per soloist and conductor pair
  soloist    TEXT NOT NULL,      -- name of the soloist who performed the piece
  conductor  TEXT NOT NULL       -- name of the conductor who led the piece
);
