CREATE TABLE shoots (
  shoot_id    INTEGER PRIMARY KEY,
  shoot_title TEXT NOT NULL          -- name of the shoot, unique to that shoot
);
CREATE TABLE crew (
  crew_id          INTEGER PRIMARY KEY,
  crew_name        TEXT NOT NULL,
  years_experience INTEGER NOT NULL  -- whole years in the trade, never NULL
);
CREATE TABLE staffing (
  shoot_id INTEGER NOT NULL,         -- one row per crew member working on one shoot
  crew_id  INTEGER NOT NULL,
  PRIMARY KEY (shoot_id, crew_id)
);
