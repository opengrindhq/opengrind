CREATE TABLE crew_members (
  member_id     INTEGER PRIMARY KEY,
  member_name   TEXT NOT NULL,
  reports_to    INTEGER,          -- member_id of the member this one reports to; NULL only for the top member
  pay_per_shift INTEGER NOT NULL  -- whole pounds paid for one shift
);
