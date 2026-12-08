-- Google joins GitHub, and one account can hold several logins. A login is a kind and a salted hash of
-- that service's account id; the hash is unique per kind, so one login belongs to one account.
-- users is NOT rebuilt: dropping it would fire question_flags' ON DELETE CASCADE and delete every flag. So users.github_hash stays,
-- unused (the logins table is the truth; accounts made from now on get a random placeholder there, since the column is
-- NOT NULL UNIQUE and SQLite can't drop it). Only github_since goes: the 30-day rule is gone, and Account.since is created_at.

CREATE TABLE logins (
  kind        TEXT NOT NULL CHECK (kind IN ('github', 'google')),
  hash        TEXT NOT NULL,                         -- HMAC(ID_SALT, "github:" + id) or HMAC(ID_SALT, "google:" + sub); never the id, name or email
  user_id     INTEGER NOT NULL REFERENCES users(id),
  created_at  TEXT NOT NULL DEFAULT (datetime('now')),
  PRIMARY KEY (kind, hash)
) WITHOUT ROWID;
CREATE INDEX logins_user ON logins(user_id);       -- an account's logins, for /me and the sign-in answer

INSERT INTO logins (kind, hash, user_id, created_at) SELECT 'github', github_hash, id, created_at FROM users;

ALTER TABLE users DROP COLUMN github_since;
