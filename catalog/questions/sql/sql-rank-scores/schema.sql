CREATE TABLE bake_entries (
  entry_id INTEGER PRIMARY KEY,
  baker    TEXT NOT NULL,
  points   INTEGER NOT NULL      -- judges' total for the entry, a whole number; higher is better
);
