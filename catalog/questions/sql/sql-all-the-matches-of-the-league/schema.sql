CREATE TABLE regatta_crews (
  crew_id   INTEGER PRIMARY KEY,
  crew_name TEXT NOT NULL      -- name on the fixture list; two crews may share it
);
