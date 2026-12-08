-- user.db: a person's own data. Never uploaded, never replaced by an update.
-- From the first release on this schema only grows: new tables, and new columns that can be empty or have a
-- default. Nothing is renamed or removed. Text ids on purpose: they never change meaning.
-- A file is upgraded by its number, so any change here raises user_version and adds a step to UserSchema.swift.
-- Every time is UTC as 'YYYY-MM-DDTHH:MM:SSZ', so they sort and move between machines. A CHECK can't be widened
-- under the only-grow rule, so CHECKs hold only rules that won't change, and open word lists stay in comments.
PRAGMA application_id = 1330074963;
PRAGMA user_version = 4;

CREATE TABLE mark (  -- set by hand
  question_id TEXT PRIMARY KEY,
  status TEXT NOT NULL CHECK (status IN ('none','attempted','solvedWithHelp','solved')),
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT, WITHOUT ROWID;
CREATE TABLE attempt (  -- an index over sessions/
  session_id TEXT PRIMARY KEY, question_id TEXT NOT NULL,
  kind TEXT NOT NULL CHECK (kind NOT GLOB '*[^a-z]*'),              -- learn, practice, interview
  started_at TEXT NOT NULL CHECK (started_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  ended_at TEXT CHECK (ended_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  outcome TEXT,
  path TEXT CHECK (path NOT GLOB '/*' AND path NOT GLOB '[A-Za-z]:*' AND path NOT GLOB '*\*' AND path NOT GLOB '*..*'),  -- relative to the app's data folder, with / as the separator
  format TEXT                                                       -- the format the attempt ran in, an open word list: a Build question's classic, machine-coding or implementation; a Codebase question's inherited-project, code-reading, assessment or on-your-own. NULL for every other attempt
) STRICT, WITHOUT ROWID;
CREATE INDEX attempt_by_question ON attempt(question_id, started_at DESC);
CREATE TABLE question_status (                                      -- kept current on every change, so Explore can filter by it
  question_id TEXT PRIMARY KEY,
  status INTEGER NOT NULL CHECK (status BETWEEN 0 AND 3),           -- 0 none, 1 attempted, 2 solved with help, 3 solved
  last_solved TEXT CHECK (last_solved GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT, WITHOUT ROWID;
CREATE TABLE my_list (id TEXT PRIMARY KEY, name TEXT NOT NULL, description TEXT, created_at TEXT NOT NULL CHECK (created_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')) STRICT, WITHOUT ROWID;
CREATE TABLE my_list_item (list_id TEXT NOT NULL REFERENCES my_list(id) ON DELETE CASCADE, pos INTEGER NOT NULL, question_id TEXT NOT NULL, group_name TEXT, subgroup_name TEXT, PRIMARY KEY (list_id, pos)) STRICT, WITHOUT ROWID;
CREATE TABLE pinned_list (list_id TEXT PRIMARY KEY, pos INTEGER NOT NULL) STRICT, WITHOUT ROWID;  -- a computed list or one of yours
CREATE TABLE follow (company_id TEXT PRIMARY KEY) STRICT, WITHOUT ROWID;  -- pinned companies; the screens say Pin
CREATE TABLE saved_post (post_id INTEGER PRIMARY KEY, saved INTEGER NOT NULL DEFAULT 0, helpful INTEGER NOT NULL DEFAULT 0, flagged INTEGER NOT NULL DEFAULT 0) STRICT;  -- posts only; a flagged question is my_flag
CREATE TABLE my_problem (id TEXT PRIMARY KEY, title TEXT NOT NULL, dossier TEXT NOT NULL CHECK (json_valid(dossier))) STRICT, WITHOUT ROWID;
CREATE TABLE my_post (client_id TEXT PRIMARY KEY, server_id INTEGER, status TEXT NOT NULL, reason TEXT, body TEXT NOT NULL CHECK (json_valid(body))) STRICT, WITHOUT ROWID;  -- status: unsent, or a status from the API. body: the API's Post
CREATE TABLE my_tap (
  question_id TEXT NOT NULL, company_id TEXT NOT NULL,
  month TEXT NOT NULL CHECK (month GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(month, 6) BETWEEN '01' AND '12'),
  stage TEXT, family TEXT, band TEXT,
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  PRIMARY KEY (question_id, company_id, month)
) STRICT, WITHOUT ROWID;  -- "I was asked this too"
CREATE TABLE my_flag (  -- a question flagged as wrong. A note lives only in outbox, until it is sent
  client_id TEXT PRIMARY KEY, question_id TEXT NOT NULL, kind TEXT NOT NULL, test_id TEXT,
  status TEXT NOT NULL,                                             -- unsent, refused, open, fixed, declined
  reason TEXT,
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  updated_at TEXT                                                   -- as the API sent it
) STRICT, WITHOUT ROWID;
CREATE INDEX my_flag_by_question ON my_flag(question_id, at DESC);
CREATE TABLE outbox (                                               -- nothing typed is lost; sent when the API answers, oldest seq first
  seq INTEGER PRIMARY KEY AUTOINCREMENT,
  id TEXT NOT NULL UNIQUE,                                          -- the write's client_id when it has one
  kind TEXT NOT NULL,                                               -- an operationId in formats/api.yaml
  target TEXT,                                                      -- what it acts on; a row waiting to retry holds back later rows with the same target
  body TEXT NOT NULL CHECK (json_valid(body)),                      -- that operation's request body
  tries INTEGER NOT NULL DEFAULT 0,
  next_at TEXT CHECK (next_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT;
CREATE TABLE draft (id INTEGER PRIMARY KEY CHECK (id = 1), body TEXT NOT NULL CHECK (json_valid(body))) STRICT;
CREATE TABLE goal (id INTEGER PRIMARY KEY CHECK (id = 1), company_id TEXT, family TEXT, band TEXT, target_on TEXT, active_list TEXT, title TEXT) STRICT;  -- title: the words a person gave their goal. active_list: the goal's list; with no goal, the list last worked in. family, band: the goal's role and level

-- The rooms. A story is yours, written once; it is used on any question it fits. A card mark is the last
-- answer to "did you know it?" on one card. Both only add tables, like everything here.
CREATE TABLE story (
  id TEXT PRIMARY KEY, title TEXT NOT NULL,
  situation TEXT NOT NULL DEFAULT '', action TEXT NOT NULL DEFAULT '', result TEXT NOT NULL DEFAULT '',   -- what was happening, what you did, what came of it
  created_at TEXT NOT NULL CHECK (created_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  updated_at TEXT NOT NULL CHECK (updated_at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT, WITHOUT ROWID;
CREATE TABLE story_theme (story_id TEXT NOT NULL REFERENCES story(id) ON DELETE CASCADE, theme_id TEXT NOT NULL, PRIMARY KEY (story_id, theme_id)) STRICT, WITHOUT ROWID;  -- a theme id from catalog.db: suggests the story on other questions
CREATE TABLE story_use (  -- this story answers this question; it can answer many, and a question can use several
  story_id TEXT NOT NULL REFERENCES story(id) ON DELETE CASCADE, question_id TEXT NOT NULL,
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  PRIMARY KEY (story_id, question_id)
) STRICT, WITHOUT ROWID;
CREATE INDEX story_use_by_question ON story_use(question_id);
CREATE TABLE card_mark (  -- the latest mark; seen counts every time you marked this card
  question_id TEXT PRIMARY KEY,
  mark TEXT NOT NULL,                                               -- knew, partly, not
  seen INTEGER NOT NULL DEFAULT 1,
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT, WITHOUT ROWID;

-- Tests a person added to a coding question in Practice, kept for their next visit. Never part of a verdict.
CREATE TABLE custom_test (
  question_id TEXT PRIMARY KEY,
  tests TEXT NOT NULL CHECK (json_valid(tests)),                    -- [{"id": …, "fields": […]}]: each field's text as typed, in the order the question takes its input
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')
) STRICT, WITHOUT ROWID;

-- A story being written or changed and not saved yet, kept so quitting loses nothing. kind 'new' is a story on a question
-- (target: the question); kind 'edit' is a change to a saved story (target: the story). Cleared when the story is saved.
CREATE TABLE story_draft (
  kind TEXT NOT NULL,                                               -- new, edit
  target TEXT NOT NULL,                                             -- a question id, or a story id
  title TEXT NOT NULL DEFAULT '',
  situation TEXT NOT NULL DEFAULT '', action TEXT NOT NULL DEFAULT '', result TEXT NOT NULL DEFAULT '',
  at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'),
  PRIMARY KEY (kind, target)
) STRICT, WITHOUT ROWID;
