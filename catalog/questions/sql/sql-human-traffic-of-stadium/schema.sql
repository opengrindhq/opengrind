CREATE TABLE reading_room_log (
  day_no    INTEGER PRIMARY KEY,  -- counts the days since the log started; a day that was never logged has no row, so its number is missing
  on_date   TEXT NOT NULL,        -- the calendar date, 'YYYY-MM-DD'
  visitors  INTEGER               -- people counted that day; NULL when the door counter broke
);
