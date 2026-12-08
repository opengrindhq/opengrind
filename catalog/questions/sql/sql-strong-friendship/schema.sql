CREATE TABLE classmate_ties (
  tie_id  INTEGER PRIMARY KEY,
  pupil_a INTEGER NOT NULL,   -- one pupil of a friendship
  pupil_b INTEGER NOT NULL    -- the other pupil; a friendship may be listed again, in either order
);
