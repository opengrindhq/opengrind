CREATE TABLE game_nights (
  night_id     INTEGER PRIMARY KEY,
  guest_tag    TEXT NOT NULL,      -- the name the guest gave at the door
  night_day    TEXT NOT NULL,      -- evening played, 'YYYY-MM-DD'
  games_played INTEGER NOT NULL,   -- games finished that evening; 0 is possible
  UNIQUE (guest_tag, night_day)    -- at most one row per guest per day
);
