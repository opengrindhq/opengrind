CREATE TABLE wards (
  ward_id   INTEGER PRIMARY KEY,
  ward_name TEXT NOT NULL
);

CREATE TABLE nurses (
  nurse_id   INTEGER PRIMARY KEY,
  full_name  TEXT NOT NULL,
  ward_id    INTEGER NOT NULL,   -- the ward this nurse works on; never NULL
  weekly_pay REAL NOT NULL       -- pounds paid per week; never NULL
);
