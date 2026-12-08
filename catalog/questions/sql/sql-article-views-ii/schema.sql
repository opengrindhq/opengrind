CREATE TABLE audio_plays (
  play_id    INTEGER PRIMARY KEY,
  visitor_no INTEGER NOT NULL,   -- the visitor who pressed play
  stop_code  TEXT NOT NULL,      -- the exhibit stop whose audio was played
  played_on  TEXT NOT NULL       -- day of the play, 'YYYY-MM-DD'
);
