CREATE TABLE zine_pieces (
  piece_id  INTEGER PRIMARY KEY,
  writer_id INTEGER NOT NULL,   -- the writer who wrote the piece
  headline  TEXT NOT NULL
);

CREATE TABLE zine_visits (
  visit_id   INTEGER PRIMARY KEY,
  reader_id  INTEGER NOT NULL,  -- who opened the piece; may be the id of a writer
  piece_id   INTEGER NOT NULL,  -- the piece that was opened
  visited_on TEXT NOT NULL      -- 'YYYY-MM-DD'
);
