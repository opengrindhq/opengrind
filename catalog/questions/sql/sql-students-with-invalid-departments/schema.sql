CREATE TABLE pupils (
  pupil_id   INTEGER PRIMARY KEY,
  full_name  TEXT NOT NULL,
  group_id   INTEGER              -- the group_id the pupil is placed in; NULL if not placed yet
);

CREATE TABLE course_groups (
  group_id    INTEGER,            -- group number; NULL for a draft group not yet numbered
  group_title TEXT NOT NULL
);
