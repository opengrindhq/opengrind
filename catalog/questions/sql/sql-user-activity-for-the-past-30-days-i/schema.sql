CREATE TABLE studio_checkins (
  checkin_id    INTEGER PRIMARY KEY,
  member_id     INTEGER NOT NULL,   -- the member who checked in
  checked_in_at TEXT NOT NULL       -- date and time of the check-in, as 'YYYY-MM-DD HH:MM:SS'
);
