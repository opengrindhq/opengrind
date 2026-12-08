CREATE TABLE bakers (
  baker_id       INTEGER PRIMARY KEY,
  name           TEXT NOT NULL,
  required_hours INTEGER NOT NULL  -- whole hours the baker must work in the month
);

CREATE TABLE shift_punches (
  punch_id    INTEGER PRIMARY KEY,
  baker_id    INTEGER NOT NULL,  -- which baker the shift belongs to
  clocked_in  TEXT NOT NULL,     -- 'YYYY-MM-DD HH:MM:SS', start of the shift
  clocked_out TEXT NOT NULL      -- 'YYYY-MM-DD HH:MM:SS', never before clocked_in
);
