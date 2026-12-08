CREATE TABLE film_catalog (
  film_id     INTEGER PRIMARY KEY,
  film_title  TEXT NOT NULL,
  family_flag TEXT              -- 'Y' means suitable for children; any other value, or NULL, means not
);

CREATE TABLE play_log (
  play_id   INTEGER PRIMARY KEY,
  film_id   INTEGER NOT NULL,   -- the film shown; always a row of film_catalog
  played_at TEXT NOT NULL       -- 'YYYY-MM-DD' or 'YYYY-MM-DD HH:MM:SS'
);
