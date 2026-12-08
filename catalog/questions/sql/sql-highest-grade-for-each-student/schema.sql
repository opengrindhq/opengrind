CREATE TABLE pupil_marks (
  pupil_id  INTEGER NOT NULL,   -- the pupil
  class_id  INTEGER NOT NULL,   -- the class; one row for each pupil and class
  mark      REAL,               -- mark out of 10; NULL if not marked yet
  PRIMARY KEY (pupil_id, class_id)
);
