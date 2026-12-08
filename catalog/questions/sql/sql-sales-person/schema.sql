CREATE TABLE bakers (
  baker_id    INTEGER PRIMARY KEY,
  baker_name  TEXT NOT NULL
);

CREATE TABLE supply_runs (
  run_id      INTEGER PRIMARY KEY,
  baker_id    INTEGER,          -- the baker who made the run; NULL when none was recorded
  cafe_name   TEXT NOT NULL,    -- the cafe the run went to; the same cafe appears in many runs
  loaves      INTEGER NOT NULL
);
