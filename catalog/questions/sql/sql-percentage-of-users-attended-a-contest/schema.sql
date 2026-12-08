CREATE TABLE bakers (
  baker_id    INTEGER PRIMARY KEY,
  baker_name  TEXT NOT NULL
);

CREATE TABLE contest_entries (
  entry_id    INTEGER PRIMARY KEY,
  baker_id    INTEGER NOT NULL,  -- the baker who entered; always a row of bakers
  contest_id  INTEGER NOT NULL   -- the contest entered; the same baker can enter it more than once
);
