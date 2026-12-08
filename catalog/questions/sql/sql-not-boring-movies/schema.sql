CREATE TABLE film_catalog (
  film_id INTEGER PRIMARY KEY,
  title   TEXT NOT NULL,
  rating  REAL NOT NULL,   -- score out of ten
  blurb   TEXT             -- one-line description; NULL when none was written
);
