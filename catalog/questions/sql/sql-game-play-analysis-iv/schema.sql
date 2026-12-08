CREATE TABLE choir_checkins (
  checkin_id INTEGER PRIMARY KEY,
  member_id  INTEGER NOT NULL,   -- the member who checked in
  checkin_on TEXT NOT NULL       -- day of the check-in, 'YYYY-MM-DD'; a member may have several on one day
);
