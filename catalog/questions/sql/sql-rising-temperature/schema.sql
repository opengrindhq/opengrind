CREATE TABLE greenhouse_readings (
  reading_id  INTEGER PRIMARY KEY,
  read_on     TEXT NOT NULL UNIQUE,   -- date of the reading, 'YYYY-MM-DD'; at most one reading per date
  degrees     REAL NOT NULL           -- temperature that day in degrees Celsius
);
