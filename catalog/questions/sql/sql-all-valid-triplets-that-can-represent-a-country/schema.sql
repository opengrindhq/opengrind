CREATE TABLE north_delegates (
  entry_id      INTEGER PRIMARY KEY,
  delegate_name TEXT NOT NULL      -- name as stored; compared exactly, case and spaces count
);

CREATE TABLE south_delegates (
  entry_id      INTEGER PRIMARY KEY,
  delegate_name TEXT NOT NULL      -- name as stored; compared exactly, case and spaces count
);

CREATE TABLE reserve_delegates (
  entry_id      INTEGER PRIMARY KEY,
  delegate_name TEXT NOT NULL      -- name as stored; compared exactly, case and spaces count
);
