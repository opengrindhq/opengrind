CREATE TABLE watch_sessions (
  watch_id   INTEGER PRIMARY KEY,
  viewer_id  INTEGER NOT NULL,   -- account that owns the session
  device_ip  TEXT NOT NULL,      -- IP address the session came from
  opened_at  TEXT NOT NULL,      -- login time, 'YYYY-MM-DD HH:MM:SS'
  closed_at  TEXT NOT NULL       -- logout time, same format, never before opened_at
);
