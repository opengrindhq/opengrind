CREATE TABLE terminal_logins (
  login_id     INTEGER PRIMARY KEY,
  patron_id    INTEGER NOT NULL,   -- library card holder who logged in
  logged_in_at TEXT NOT NULL       -- 'YYYY-MM-DD HH:MM:SS', the moment of the login
);
