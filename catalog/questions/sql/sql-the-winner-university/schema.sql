CREATE TABLE ferncliff_scores (
  entry_id   INTEGER PRIMARY KEY,
  student_id INTEGER NOT NULL,  -- a Ferncliff student; repeats when the student sat more than one exam
  score      INTEGER NOT NULL   -- points on one exam, 0 to 100
);
CREATE TABLE marlow_scores (
  entry_id   INTEGER PRIMARY KEY,
  student_id INTEGER NOT NULL,  -- a Marlow student; repeats when the student sat more than one exam
  score      INTEGER NOT NULL   -- points on one exam, 0 to 100
);
