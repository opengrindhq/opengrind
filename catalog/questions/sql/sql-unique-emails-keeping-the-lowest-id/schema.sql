CREATE TABLE choir_roster (
  roster_id   INTEGER NOT NULL UNIQUE,   -- unique sign-up number
  singer_name TEXT NOT NULL,
  email       TEXT NOT NULL               -- address the singer gave; never NULL
);
