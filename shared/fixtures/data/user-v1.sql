-- user.db, version 1: a person's own data. Never uploaded, never replaced by an update.
-- From the first release on this schema only grows: new tables, and new columns that can be empty or have a
-- default. Nothing is renamed or removed. Text ids on purpose: they never change meaning.
-- Every time is UTC as 'YYYY-MM-DDTHH:MM:SSZ', so they sort and move between machines. A CHECK can't be widened
-- under the only-grow rule, so CHECKs hold only rules that won't change, and open word lists stay in comments.
PRAGMA application_id = 1330074963;
PRAGMA user_version = 1;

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
  path TEXT CHECK (path NOT GLOB '/*' AND path NOT GLOB '[A-Za-z]:*' AND path NOT GLOB '*\*' AND path NOT GLOB '*..*')  -- relative to the app's data folder, with / as the separator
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
CREATE TABLE follow (company_id TEXT PRIMARY KEY) STRICT, WITHOUT ROWID;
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
CREATE TABLE goal (id INTEGER PRIMARY KEY CHECK (id = 1), company_id TEXT, family TEXT, band TEXT, target_on TEXT, active_list TEXT, title TEXT) STRICT;  -- title: the words a person gave their goal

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

-- sample rows: one or more in every table, the way version 1 of the app writes them
INSERT INTO mark VALUES ('two-sum', 'solved', '2026-11-01T09:00:00Z'), ('lru-cache', 'attempted', '2026-11-02T10:30:00Z'), ('old-copy', 'solvedWithHelp', '2026-10-30T08:00:00Z');
INSERT INTO attempt VALUES ('11111111-1111-4111-8111-111111111111', 'two-sum', 'practice', '2026-11-01T08:50:00Z', '2026-11-01T09:00:00Z', 'passed', 'sessions/2026-11-01-0850-two-sum-aaaaaa'),
  ('22222222-2222-4222-8222-222222222222', 'lru-cache', 'interview', '2026-11-02T10:00:00Z', NULL, NULL, 'sessions/2026-11-02-1000-lru-cache-bbbbbb'),
  ('33333333-3333-4333-8333-333333333333', 'old-copy', 'learn', '2026-10-30T07:30:00Z', '2026-10-30T08:00:00Z', 'learned', NULL);
INSERT INTO question_status VALUES ('two-sum', 3, '2026-11-01T09:00:00Z'), ('lru-cache', 1, NULL), ('old-copy', 2, '2026-10-30T08:00:00Z');
INSERT INTO my_list VALUES ('mine-1', 'Warm-ups', 'Easy ones first', '2026-10-15T12:00:00Z');
INSERT INTO my_list_item VALUES ('mine-1', 0, 'two-sum', 'Arrays', NULL), ('mine-1', 1, 'old-copy', 'Arrays', 'Hash maps');
INSERT INTO pinned_list VALUES ('dsa-100', 0), ('mine-1', 1);
INSERT INTO follow VALUES ('example-company');
INSERT INTO saved_post VALUES (101, 1, 1, 0), (102, 0, 0, 1);
INSERT INTO my_problem VALUES ('my-own', 'A problem I wrote', '{"id":"my-own"}');
INSERT INTO my_post VALUES ('aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa', 77, 'live', NULL, '{"client_id":"aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa","company_id":"example-company","interviewed_on":"2026-10","rounds":[{"stage":"loop","kind":"dsa"}]}');
INSERT INTO my_tap VALUES ('two-sum', 'example-company', '2026-10', 'loop', 'swe', 'mid', '2026-11-01T09:05:00Z');
INSERT INTO my_flag VALUES ('bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb', 'lru-cache', 'statement', NULL, 'open', NULL, '2026-11-02T11:00:00Z', '2026-11-03 06:00:00');
INSERT INTO outbox (id, kind, target, body, tries, next_at) VALUES ('cccccccc-cccc-4ccc-8ccc-cccccccccccc', 'flagQuestion', 'lru-cache', '{"client_id":"cccccccc-cccc-4ccc-8ccc-cccccccccccc","question_id":"lru-cache","kind":"other","note":"a note"}', 2, '2026-11-08T10:00:00Z');
INSERT INTO draft VALUES (1, '{"company":"example-company","rounds":[{"questions":[{"id":"old-copy"}]}]}');
INSERT INTO goal VALUES (1, 'example-company', 'swe', 'mid', '2026-12-01', 'mine-1', 'Onsite in December');

INSERT INTO story VALUES ('11111111-aaaa-4aaa-8aaa-111111111111', 'The late migration', 'A migration slipped.', 'I cut scope.', 'We shipped on time.', '2026-10-20T10:00:00Z', '2026-10-21T10:00:00Z');
INSERT INTO story_theme VALUES ('11111111-aaaa-4aaa-8aaa-111111111111', 'deadline');
INSERT INTO story_use VALUES ('11111111-aaaa-4aaa-8aaa-111111111111', 'story-late-project', '2026-10-21T10:05:00Z');
INSERT INTO card_mark VALUES ('card-process-versus-thread', 'partly', 2, '2026-11-01T09:10:00Z');
