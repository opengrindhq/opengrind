CREATE TABLE ferry_headcounts (
  head_id    INTEGER PRIMARY KEY,  -- number of the headcount; a missing number means nothing was recorded
  passengers INTEGER NOT NULL      -- people counted at that point
);
