CREATE TABLE ferry_tallies (
  tally_id   INTEGER PRIMARY KEY,
  fare_pence INTEGER NOT NULL,   -- the fare in pence; each fare appears in at most one row
  riders     INTEGER NOT NULL    -- how many riders paid this fare; 0 or more, never NULL
);
