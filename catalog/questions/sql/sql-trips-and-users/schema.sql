CREATE TABLE people (
  person_id  INTEGER PRIMARY KEY,
  name       TEXT NOT NULL,
  barred     INTEGER NOT NULL      -- 1 if barred from the ferry, 0 if not
);

CREATE TABLE crossings (
  crossing_id  INTEGER PRIMARY KEY,
  sailed_on    TEXT NOT NULL,       -- 'YYYY-MM-DD'
  passenger_id INTEGER NOT NULL,    -- person_id of the passenger
  skipper_id   INTEGER NOT NULL,    -- person_id of the skipper
  cancelled_by TEXT                 -- 'passenger' or 'skipper'; NULL when the crossing went ahead
);
