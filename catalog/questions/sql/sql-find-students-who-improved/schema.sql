CREATE TABLE mock_results (
  result_id  INTEGER PRIMARY KEY,
  pupil      TEXT NOT NULL,      -- the pupil's name; one name is one pupil
  subject    TEXT NOT NULL,      -- subject sat, for example 'Maths'
  sat_on     TEXT NOT NULL,      -- day of the exam, 'YYYY-MM-DD'; unique per pupil and subject
  score      REAL NOT NULL       -- mark gained in this exam; never NULL
);
