CREATE TABLE pupils (
  pupil_id      INTEGER PRIMARY KEY,
  pupil_name    TEXT NOT NULL UNIQUE,
  home_district TEXT NOT NULL      -- one of 'harbour', 'hillside', 'riverside'; a district can have no pupils
);
