CREATE TABLE fixtures (
  fixture_id INTEGER PRIMARY KEY,
  home_team  TEXT NOT NULL,      -- team playing at home
  away_team  TEXT NOT NULL,      -- team playing away
  home_goals INTEGER NOT NULL,   -- goals scored by the home team
  away_goals INTEGER NOT NULL    -- goals scored by the away team
);
