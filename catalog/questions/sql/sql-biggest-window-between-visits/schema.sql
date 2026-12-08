CREATE TABLE studio_sessions (
  session_id  INTEGER PRIMARY KEY,
  member_id   INTEGER NOT NULL,   -- the member who came in
  visited_on  TEXT NOT NULL       -- day of the visit, 'YYYY-MM-DD'; several visits can share a day
);
