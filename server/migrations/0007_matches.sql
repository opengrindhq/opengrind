-- /v1/match. `matches` holds the saved answers: the same text and shortlist within 30 days is answered from here and asks the model nothing.
-- Nothing in it is a person's words: `hash` is a digest of the text and the shortlist, `answer` is only ids from that shortlist.
-- `match_counts` holds the daily limits, one row for each account and day (scope 'u:<user id>') and one for everyone (scope 'all'). A place is
-- taken from it, in one statement, before the model is asked, and given back if the call fails; so a limit is a row read, not a count of rows.
CREATE TABLE matches (
  id          INTEGER PRIMARY KEY,
  user_id     INTEGER NOT NULL REFERENCES users(id),
  hash        TEXT NOT NULL,                            -- SHA-256 of the text and the shortlist
  answer      TEXT NOT NULL,                            -- the picks, as JSON: [{"id": ..., "confidence": ...}]
  created_at  TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE INDEX matches_hash ON matches(hash, created_at);   -- a saved answer

CREATE TABLE match_counts (
  scope  TEXT NOT NULL,                                   -- 'u:<user id>' or 'all'
  day    TEXT NOT NULL,                                   -- UTC
  n      INTEGER NOT NULL,
  PRIMARY KEY (scope, day)
) WITHOUT ROWID;
