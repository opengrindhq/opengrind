CREATE TABLE gym_checkins (
  checkin_id    INTEGER PRIMARY KEY,
  member_id     INTEGER NOT NULL,     -- the member who came in
  checked_in_at TEXT NOT NULL,        -- 'YYYY-MM-DD HH:MM:SS'; unique for each member
  zone          TEXT NOT NULL         -- part of the gym used, such as 'climb'
);
