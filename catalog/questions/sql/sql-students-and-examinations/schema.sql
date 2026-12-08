CREATE TABLE pupils (
  pupil_id    INTEGER PRIMARY KEY,
  pupil_name  TEXT NOT NULL
);

CREATE TABLE instruments (
  instrument_code   TEXT PRIMARY KEY,
  instrument_label  TEXT NOT NULL
);

CREATE TABLE grade_sittings (
  sitting_id       INTEGER PRIMARY KEY,
  pupil_id         INTEGER NOT NULL,  -- who sat the test
  instrument_code  TEXT NOT NULL,     -- which instrument it was for
  sat_on           TEXT NOT NULL      -- day of the test, 'YYYY-MM-DD'
);
