CREATE TABLE members (
  member_id   INTEGER PRIMARY KEY,
  member_name TEXT NOT NULL
);

CREATE TABLE films (
  film_id    INTEGER PRIMARY KEY,
  film_title TEXT NOT NULL
);

CREATE TABLE scores (
  score_id  INTEGER PRIMARY KEY,
  member_id INTEGER NOT NULL,    -- who gave the score
  film_id   INTEGER NOT NULL,    -- which film was scored
  stars     INTEGER NOT NULL,    -- whole number, 1 to 5
  scored_on TEXT NOT NULL        -- day given, 'YYYY-MM-DD'
);
