CREATE TABLE press_log (
  entry_id    INTEGER PRIMARY KEY,
  machine_id  INTEGER NOT NULL,   -- machine that logged the entry
  process_ref TEXT NOT NULL,      -- one process; its start and end entries share it
  phase       TEXT NOT NULL,      -- 'start' or 'end'
  stamp       TEXT NOT NULL       -- 'YYYY-MM-DD HH:MM:SS', may have fractional seconds
);
