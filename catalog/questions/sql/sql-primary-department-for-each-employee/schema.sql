CREATE TABLE crew_postings (
  posting_id INTEGER PRIMARY KEY,
  member_id  INTEGER NOT NULL,   -- crew member; a member can have several postings
  unit       TEXT NOT NULL,      -- the unit this posting is for
  home_flag  TEXT NOT NULL       -- 'Y' if this unit is the member's home, 'N' otherwise
);
