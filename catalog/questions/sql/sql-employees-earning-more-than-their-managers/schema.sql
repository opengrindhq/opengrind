CREATE TABLE ferry_crew (
  crew_id   INTEGER PRIMARY KEY,
  full_name TEXT NOT NULL,
  pay       REAL NOT NULL,   -- monthly pay in pounds; never NULL
  lead_id   INTEGER          -- crew_id of the person who leads this one; NULL for the top of the chain
);
