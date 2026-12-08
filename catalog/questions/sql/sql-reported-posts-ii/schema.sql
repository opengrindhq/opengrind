CREATE TABLE board_flags (
  flag_id    INTEGER PRIMARY KEY,
  post_id    INTEGER NOT NULL,   -- the note that was flagged
  flagged_on TEXT NOT NULL,      -- day of the flag, 'YYYY-MM-DD'
  reason     TEXT NOT NULL       -- e.g. 'spam' or 'abuse'
);

CREATE TABLE board_takedowns (
  takedown_id   INTEGER PRIMARY KEY,
  post_id       INTEGER NOT NULL, -- the note that was removed
  taken_down_on TEXT NOT NULL     -- day of the removal, 'YYYY-MM-DD'
);
