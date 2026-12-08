-- The community database: only what people do in the app. It holds no source, link, raw text, title or
-- exact day of anything imported, and nothing that is imported ever enters it. The Publisher reads it by updated_at.
-- Nothing is hard-deleted: a change sets status and updated_at, so the next publish sees a removal or a ban.
-- (One exception: closed question flags go after 180 days, so a stranger's note doesn't outlive its use.)
-- Rows written count against D1's free plan, 100,000 a day, and an index entry counts as a row. The comments say how many.

CREATE TABLE users (
  id            INTEGER PRIMARY KEY,
  github_hash   TEXT NOT NULL UNIQUE,                -- salted hash of the GitHub user id, never the id or login
  github_since  TEXT NOT NULL,                       -- when the GitHub account was made, for the 30-day rule
  banned        INTEGER NOT NULL DEFAULT 0 CHECK (banned IN (0, 1)),
  flags_muted   INTEGER NOT NULL DEFAULT 0 CHECK (flags_muted IN (0, 1)),  -- set when an account sends repeated junk; only flags notice it
  created_at    TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at    TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE INDEX users_updated ON users(updated_at);

-- A post: 4 rows (the post and its three indexes), then 1 row for each round and each question it names.
CREATE TABLE posts (
  id              INTEGER PRIMARY KEY,
  client_id       TEXT NOT NULL UNIQUE,              -- the app's UUID: sending the same post again finds this row and adds nothing
  user_id         INTEGER NOT NULL REFERENCES users(id),
  company_id      TEXT NOT NULL CHECK (length(company_id) BETWEEN 1 AND 120 AND company_id NOT GLOB '*[^a-z0-9-]*'),  -- shape only: the Publisher holds the catalog
  family          TEXT CHECK (family IS NULL OR (length(family) BETWEEN 1 AND 120 AND family NOT GLOB '*[^a-z0-9-]*')),
  band            TEXT CHECK (band IN ('intern', 'entry', 'mid', 'senior', 'staff', 'principal')),
  role_text       TEXT,                              -- only when the ladder had no match
  level_text      TEXT,
  location        TEXT,
  interviewed_on  TEXT NOT NULL CHECK (interviewed_on GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' OR interviewed_on GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]-[0-3][0-9]'),
  outcome         TEXT CHECK (outcome IN ('offer', 'rejected', 'waiting', 'withdrew')),
  notes           TEXT,
  shown_name      TEXT,                              -- null when the post is anonymous
  status          TEXT NOT NULL DEFAULT 'held' CHECK (status IN ('held', 'live', 'hidden', 'removed')),  -- held: waiting for the review
  reason          TEXT,                              -- why a post was refused, written to its author
  helpful         INTEGER NOT NULL DEFAULT 0,        -- votes and flags change these two, which moves updated_at
  flags           INTEGER NOT NULL DEFAULT 0,
  created_at      TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at      TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE INDEX posts_user ON posts(user_id, created_at);  -- a person's posts today; /me
CREATE INDEX posts_updated ON posts(updated_at);

CREATE TABLE post_rounds (
  post_id  INTEGER NOT NULL REFERENCES posts(id),
  pos      INTEGER NOT NULL CHECK (pos BETWEEN 1 AND 12),
  stage    TEXT NOT NULL CHECK (length(stage) BETWEEN 1 AND 120 AND stage NOT GLOB '*[^a-z0-9-]*'),
  kind     TEXT NOT NULL CHECK (length(kind) BETWEEN 1 AND 120 AND kind NOT GLOB '*[^a-z0-9-]*'),   -- a round kind id from the taxonomy; the taxonomy says its category
  minutes  INTEGER CHECK (minutes BETWEEN 5 AND 600),
  notes    TEXT,
  PRIMARY KEY (post_id, pos)
) WITHOUT ROWID;

CREATE TABLE post_questions (
  post_id      INTEGER NOT NULL REFERENCES posts(id),
  pos          INTEGER NOT NULL,                     -- the round
  seq          INTEGER NOT NULL CHECK (seq BETWEEN 0 AND 7),
  question_id  TEXT CHECK (question_id IS NULL OR (length(question_id) BETWEEN 1 AND 120 AND question_id NOT GLOB '*[^a-z0-9-]*')),
  request_id   INTEGER REFERENCES question_requests(id),   -- or a question the catalog doesn't have yet
  variant      TEXT,
  PRIMARY KEY (post_id, pos, seq),
  CHECK ((question_id IS NULL) <> (request_id IS NULL))
) WITHOUT ROWID;

-- A question people name that the catalog doesn't have yet. client_key makes a retry add nothing.
CREATE TABLE question_requests (
  id           INTEGER PRIMARY KEY,
  client_key   TEXT NOT NULL UNIQUE,
  user_id      INTEGER NOT NULL REFERENCES users(id),
  title        TEXT NOT NULL,
  description  TEXT,
  category     TEXT CHECK (category IN ('dsa', 'build', 'system-design', 'sql', 'behavioural', 'fundamentals', 'debug-review')),
  status       TEXT NOT NULL DEFAULT 'pending' CHECK (status IN ('pending', 'stubbed', 'merged', 'duplicate', 'rejected')),
  merged_into  TEXT,
  created_at   TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at   TEXT NOT NULL DEFAULT (datetime('now'))
);

-- "I was asked this too": 3 rows each (the tap and two indexes). One per person, question, company and month;
-- the unique index starts with the person and then the month, so a person's cap for a month is a count of at most that many index entries.
-- It has no daily count, which would cost a fourth row. The Publisher caps each person again when it counts (formats/publisher.json, community).
CREATE TABLE taps (
  id           INTEGER PRIMARY KEY,
  user_id      INTEGER NOT NULL REFERENCES users(id),
  month        TEXT NOT NULL CHECK (month GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]'),
  question_id  TEXT NOT NULL CHECK (length(question_id) BETWEEN 1 AND 120 AND question_id NOT GLOB '*[^a-z0-9-]*'),
  company_id   TEXT NOT NULL CHECK (length(company_id) BETWEEN 1 AND 120 AND company_id NOT GLOB '*[^a-z0-9-]*'),
  stage        TEXT CHECK (stage IS NULL OR (length(stage) BETWEEN 1 AND 120 AND stage NOT GLOB '*[^a-z0-9-]*')),
  family       TEXT CHECK (family IS NULL OR (length(family) BETWEEN 1 AND 120 AND family NOT GLOB '*[^a-z0-9-]*')),
  band         TEXT CHECK (band IN ('intern', 'entry', 'mid', 'senior', 'staff', 'principal')),
  status       TEXT NOT NULL DEFAULT 'live' CHECK (status IN ('live', 'removed')),
  created_at   TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at   TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE UNIQUE INDEX one_tap ON taps(user_id, month, question_id, company_id);
CREATE INDEX taps_updated ON taps(updated_at);

-- One helpful vote per person and post. Taking it back sets the status.
CREATE TABLE votes (
  post_id     INTEGER NOT NULL REFERENCES posts(id),
  user_id     INTEGER NOT NULL REFERENCES users(id),
  status      TEXT NOT NULL DEFAULT 'live' CHECK (status IN ('live', 'removed')),
  created_at  TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at  TEXT NOT NULL DEFAULT (datetime('now')),
  PRIMARY KEY (post_id, user_id)
) WITHOUT ROWID;

-- A person's flag on someone's post. Three hide a post until the review has read it.
CREATE TABLE post_flags (
  post_id     INTEGER NOT NULL REFERENCES posts(id),
  user_id     INTEGER NOT NULL REFERENCES users(id),
  reason      TEXT,
  created_at  TEXT NOT NULL DEFAULT (datetime('now')),
  PRIMARY KEY (post_id, user_id)
) WITHOUT ROWID;
CREATE INDEX post_flags_user ON post_flags(user_id, created_at);

-- Someone says a question is wrong. Only a job reads this; nothing publishes or exports it.
-- The same tables as the old database had, because the flag job reads them by these names.
-- note is sealed by the Worker, and is emptied when the flag closes or after 60 days.
CREATE TABLE question_flags (
  id           INTEGER PRIMARY KEY,
  client_id    TEXT NOT NULL UNIQUE,
  user_id      INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  question_id  TEXT NOT NULL,                        -- shape only: a job checks it against the catalog
  kind         TEXT NOT NULL CHECK (kind IN ('statement', 'test', 'solution', 'other')),
  test_id      TEXT,
  note         TEXT CHECK (note IS NULL OR (note GLOB 'v[0-9]*' AND length(note) <= 6000)),  -- refuses plain text
  status       TEXT NOT NULL DEFAULT 'open' CHECK (status IN ('open', 'fixed', 'declined', 'junk')),
  created_at   TEXT NOT NULL DEFAULT (datetime('now')),
  updated_at   TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE UNIQUE INDEX one_open_flag ON question_flags(user_id, question_id) WHERE status = 'open';
CREATE INDEX question_flags_user ON question_flags(user_id, created_at);
CREATE INDEX question_flags_open ON question_flags(question_id) WHERE status = 'open';
CREATE TABLE flag_days (day TEXT PRIMARY KEY, n INTEGER NOT NULL) WITHOUT ROWID;   -- one row a day, so the all-users cap costs one read

-- The recovery screen's Send report: the step it stopped at, counted per day, and nothing else. No account.
CREATE TABLE recovery_reports (day TEXT NOT NULL, step TEXT NOT NULL, n INTEGER NOT NULL, PRIMARY KEY (day, step)) WITHOUT ROWID;
