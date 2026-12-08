CREATE TABLE logged_ids (
  log_id  INTEGER PRIMARY KEY,  -- unique whole number for one logged reading; never NULL
  station TEXT NOT NULL         -- station that wrote the reading
);
