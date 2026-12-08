CREATE TABLE crew_members (
  member_id   INTEGER PRIMARY KEY,
  member_name TEXT NOT NULL,
  crew_code   TEXT NOT NULL      -- the crew the member belongs to; never NULL
);
