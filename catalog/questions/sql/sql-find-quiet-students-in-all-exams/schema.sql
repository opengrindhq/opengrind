CREATE TABLE pupils (
  pupil_id   INTEGER PRIMARY KEY,
  pupil_name TEXT NOT NULL
);

CREATE TABLE sittings (
  sitting_id INTEGER PRIMARY KEY,
  exam_code  TEXT NOT NULL,      -- which exam, such as MATH1
  pupil_id   INTEGER NOT NULL,   -- the pupil who sat it
  mark       REAL NOT NULL       -- the mark that pupil got; never NULL
);
