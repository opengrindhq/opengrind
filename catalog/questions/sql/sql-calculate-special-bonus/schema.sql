CREATE TABLE bakers (
  baker_no    INTEGER PRIMARY KEY,   -- unique number of the baker
  given_name  TEXT NOT NULL,         -- first name, as typed
  weekly_wage INTEGER NOT NULL       -- weekly pay, a whole number
);
