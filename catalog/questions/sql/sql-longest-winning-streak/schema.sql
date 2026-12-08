CREATE TABLE league_matches (
  player    TEXT NOT NULL,     -- player's name; no two players share a name
  match_no  INTEGER NOT NULL,  -- order of this match for this player; unique per player
  outcome   TEXT NOT NULL,     -- 'W' win, 'D' draw, 'L' loss
  PRIMARY KEY (player, match_no)
);
