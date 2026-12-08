CREATE TABLE gardeners (
  gardener_id INTEGER PRIMARY KEY,
  handle      TEXT NOT NULL UNIQUE   -- the gardener's name, always lowercase
);

CREATE TABLE watches (
  watcher_id  INTEGER NOT NULL,      -- gardener_id of the one who watches
  watched_id  INTEGER NOT NULL       -- gardener_id of the one being watched; the same pair may appear on several rows
);
