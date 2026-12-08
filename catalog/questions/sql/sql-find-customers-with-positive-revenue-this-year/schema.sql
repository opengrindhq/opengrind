CREATE TABLE club_yearly_spend (
  member_id  INTEGER NOT NULL,   -- the club member
  spend_year INTEGER NOT NULL,   -- calendar year, for example 2025
  revenue    REAL NOT NULL,      -- pounds the member brought in that year; may be zero or negative
  PRIMARY KEY (member_id, spend_year)
);
