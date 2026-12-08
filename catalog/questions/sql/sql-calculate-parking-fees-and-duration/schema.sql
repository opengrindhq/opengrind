CREATE TABLE parking_stays (
  stay_id    INTEGER PRIMARY KEY,
  plate      TEXT NOT NULL,      -- vehicle registration; one car can have many stays
  lot        TEXT NOT NULL,      -- name of the car park used
  entered_at TEXT NOT NULL,      -- 'YYYY-MM-DD HH:MM:SS', when the car came in
  left_at    TEXT NOT NULL,      -- 'YYYY-MM-DD HH:MM:SS', when it left; always after entered_at
  fee_paid   REAL NOT NULL       -- pounds paid for this stay; can be 0
);
