CREATE TABLE bakers (
  baker_id      INTEGER PRIMARY KEY,
  baker_name    TEXT NOT NULL,
  annual_pay    INTEGER NOT NULL,   -- yearly pay in pounds
  lead_baker_id INTEGER             -- baker_id of the lead baker; NULL for a baker with no lead at all
);
