-- catalog.db: what every screen reads. Read-only on the device, rebuilt at any time.
-- PRAGMA user_version is the schema number and equals `schema` in latest.json. A new table or column
-- does not raise it: shards are copied by named column, so an older app ignores what it doesn't know.
-- A file made before a column existed is made again when this app opens it (CatalogFile.isUsable), because a shard fills only the columns a file has.
-- Removing, renaming or changing the meaning of anything raises it, and is published under a new /vN/. So does a
-- new word in a CHECK list or a table moved between shards, because an older app's copy would fail on them.
-- Lists of names in one cell (known_as, aliases) are joined with a newline.
-- rid and cid: see idHash in shards.json. There are no foreign keys, because shards land at different
-- times; the Publisher's checks look for orphans before a publish.
-- A month is 'YYYY-MM'. A row with no post behind it is never finer; a post's row may carry a day.
PRAGMA application_id = 1330070348;
PRAGMA user_version = 1;

-- core ------------------------------------------------------------------------------------------
CREATE TABLE category (id TEXT PRIMARY KEY, name TEXT NOT NULL, answer TEXT NOT NULL, sort INTEGER NOT NULL, n INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE track (id TEXT PRIMARY KEY, category_id TEXT NOT NULL, name TEXT NOT NULL, sort INTEGER NOT NULL, n INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE topic (id TEXT PRIMARY KEY, track_id TEXT NOT NULL, name TEXT NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE question (
  rid INTEGER PRIMARY KEY, id TEXT NOT NULL UNIQUE,
  category_id TEXT NOT NULL, track_id TEXT NOT NULL, topic_id TEXT NOT NULL,
  title TEXT NOT NULL, summary TEXT NOT NULL, known_as TEXT NOT NULL DEFAULT '',
  difficulty INTEGER NOT NULL CHECK (difficulty BETWEEN 1 AND 4),   -- easy, medium, hard, expert
  answer TEXT NOT NULL CHECK (answer IN ('code','build','design','query','story','card','fix','review')),
  status TEXT NOT NULL,
  modes INTEGER NOT NULL,                                           -- bits: 1 practice, 2 learn, 4 interview
  tests_hash TEXT, tests_bytes INTEGER NOT NULL DEFAULT 0,          -- names t/<hash>; NULL when it has no hidden tests
  formats INTEGER,                                                  -- a Build question with a blueprint: bits 1 classic, 2 machine coding, 4 implementation; NULL otherwise, and the question stays talk-and-board. A Codebase question (answer fix): bits 1 inherited project, 2 code reading, 4 assessment, 8 on your own
  held_hash TEXT, held_bytes INTEGER NOT NULL DEFAULT 0             -- names t/<hash>: what a Codebase room holds back (bugs, explain keys, reference, chapter, dossier), loaded only by the code that needs it; NULL for every other question
) STRICT;
CREATE INDEX question_browse ON question(category_id, track_id, difficulty);
CREATE TABLE question_topic (rid INTEGER NOT NULL, topic_id TEXT NOT NULL, PRIMARY KEY (rid, topic_id)) STRICT, WITHOUT ROWID;  -- the topics beside the main one
CREATE INDEX question_topic_by_topic ON question_topic(topic_id, rid);
CREATE TABLE question_former (old_id TEXT PRIMARY KEY, qid TEXT NOT NULL) STRICT, WITHOUT ROWID;   -- an id a merged question used to have, from its `formerIds`; a link or a tag that names old_id lands on qid
CREATE TABLE company (cid INTEGER PRIMARY KEY, id TEXT NOT NULL UNIQUE, name TEXT NOT NULL, aliases TEXT NOT NULL DEFAULT '') STRICT;
CREATE TABLE role_family (id TEXT PRIMARY KEY, name TEXT NOT NULL, sort INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE level_band (id TEXT PRIMARY KEY, name TEXT NOT NULL, sort INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE ladder (cid INTEGER NOT NULL, family TEXT NOT NULL, band TEXT NOT NULL, label TEXT NOT NULL, aliases TEXT NOT NULL DEFAULT '', PRIMARY KEY (cid, family, band)) STRICT, WITHOUT ROWID;
CREATE TABLE stage (id TEXT PRIMARY KEY, name TEXT NOT NULL, sort INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE round_kind (id TEXT PRIMARY KEY, name TEXT NOT NULL, category_id TEXT, sort INTEGER NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE named_round (id TEXT PRIMARY KEY, name TEXT NOT NULL) STRICT, WITHOUT ROWID;
CREATE TABLE theme (id TEXT PRIMARY KEY, category_id TEXT NOT NULL, name TEXT NOT NULL) STRICT, WITHOUT ROWID;

-- content-00 to content-63 ----------------------------------------------------------------------
CREATE TABLE question_page (rid INTEGER PRIMARY KEY, page BLOB NOT NULL) STRICT;  -- the question file without hidden tests, as UTF-8 JSON; its shard is rid % 64

-- evidence --------------------------------------------------------------------------------------
CREATE TABLE q_stats (
  rid INTEGER PRIMARY KEY,
  n_all INTEGER NOT NULL DEFAULT 0, n_90d INTEGER NOT NULL DEFAULT 0, n_6mo INTEGER NOT NULL DEFAULT 0, n_12mo INTEGER NOT NULL DEFAULT 0,
  companies INTEGER NOT NULL DEFAULT 0,                             -- companies with reports
  tagged INTEGER NOT NULL DEFAULT 0,                                -- companies with a tag: how many companies, never how many times
  last_on TEXT CHECK (last_on GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(last_on, 6) BETWEEN '01' AND '12'),  -- newest report month
  score REAL NOT NULL DEFAULT 0,                                    -- sorts only; no screen shows it
  months TEXT NOT NULL DEFAULT '',                                  -- reports per month for the chart: 'YYYY-MM:n,YYYY-MM:n'; jobs/verify/formats.py checks it
  top_companies TEXT NOT NULL DEFAULT ''                            -- Explore's three names, highest qc.score first, joined with ', '
) STRICT;
CREATE TABLE qc (                                                   -- one row when a tag or a report links the pair
  cid INTEGER NOT NULL, rid INTEGER NOT NULL,
  n_all INTEGER NOT NULL DEFAULT 0, n_6mo INTEGER NOT NULL DEFAULT 0, n_12mo INTEGER NOT NULL DEFAULT 0,  -- reports only
  last_on TEXT CHECK (last_on GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(last_on, 6) BETWEEN '01' AND '12'),
  tag INTEGER NOT NULL DEFAULT 0 CHECK (tag IN (0, 1)),            -- A fact shown beside reports: it adds nothing to any count above
  tag_window TEXT CHECK (tag_window IN ('30d','3mo','6mo','older','any')),  -- a recency window for the tag, not a date
  tag_band TEXT CHECK (tag_band IN ('high','medium','low')),
  score REAL NOT NULL DEFAULT 0,                                    -- sorts only; no screen shows it
  PRIMARY KEY (cid, rid),
  CHECK (tag = 1 OR n_all > 0),
  CHECK (tag = 1 OR (tag_window IS NULL AND tag_band IS NULL))
) STRICT, WITHOUT ROWID;
CREATE INDEX qc_by_question ON qc(rid, score DESC);
CREATE INDEX qc_by_company ON qc(cid, score DESC);
CREATE TABLE qc_level (cid INTEGER NOT NULL, family TEXT NOT NULL, band TEXT NOT NULL, rid INTEGER NOT NULL, n INTEGER NOT NULL, score REAL NOT NULL, PRIMARY KEY (cid, family, band, rid)) STRICT, WITHOUT ROWID;
CREATE TABLE sighting (
  rid INTEGER NOT NULL, cid INTEGER NOT NULL, on_date TEXT NOT NULL, stage TEXT, family TEXT, band TEXT,
  post_id INTEGER, variant TEXT, location TEXT,                     -- only on a post's row
  CHECK (post_id IS NOT NULL OR (on_date GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(on_date, 6) BETWEEN '01' AND '12' AND variant IS NULL AND location IS NULL)),
  CHECK (post_id IS NULL OR on_date GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' OR on_date GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]-[0-3][0-9]')
) STRICT;
CREATE INDEX sighting_by_question ON sighting(rid, on_date DESC);
CREATE TABLE c_stats (                                              -- not on company, so that core doesn't change every day
  cid INTEGER PRIMARY KEY, tier INTEGER NOT NULL, reports INTEGER NOT NULL DEFAULT 0, questions INTEGER NOT NULL DEFAULT 0, times INTEGER NOT NULL DEFAULT 0,
  last_on TEXT CHECK (last_on GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(last_on, 6) BETWEEN '01' AND '12'),
  build_format TEXT,                                                -- classic, machine-coding or implementation: the format most of its Build rounds take; NULL with too few rounds or no clear majority
  codebase_format TEXT                                              -- inherited-project, code-reading or assessment: the format most of its AI-assisted rounds take, by the same rule; NULL with too few rounds or no clear majority
) STRICT;
CREATE INDEX c_stats_rank ON c_stats(tier, reports DESC);

-- lists: lid and gid mean something only inside this shard; list.id is the lasting name ------------
CREATE TABLE list (
  lid INTEGER PRIMARY KEY, id TEXT NOT NULL UNIQUE, name TEXT NOT NULL, description TEXT NOT NULL DEFAULT '',
  kind TEXT NOT NULL CHECK (kind IN ('path','company','loop-plan','category')),
  cid INTEGER, family TEXT, band TEXT, category_id TEXT, n INTEGER NOT NULL, built_on TEXT NOT NULL
) STRICT;
CREATE TABLE list_group (gid INTEGER PRIMARY KEY, lid INTEGER NOT NULL, parent INTEGER, pos INTEGER NOT NULL, name TEXT NOT NULL) STRICT;
CREATE TABLE list_item (
  lid INTEGER NOT NULL, pos INTEGER NOT NULL, rid INTEGER NOT NULL, gid INTEGER,
  tier INTEGER NOT NULL DEFAULT 1 CHECK (tier IN (1, 2)),           -- 1 core, 2 stretch
  over_since TEXT CHECK (over_since GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]-[0-3][0-9]'),  -- the day it first ranked past 1.25 x the list's size; only the Publisher reads it. A member leaves two weeks after this
  PRIMARY KEY (lid, pos)
) STRICT, WITHOUT ROWID;
CREATE TABLE list_change (lid INTEGER NOT NULL, rid INTEGER NOT NULL, change TEXT NOT NULL CHECK (change IN ('add','drop')), on_date TEXT NOT NULL) STRICT;

-- loops: computed from reports (at least 5) with one time window, or contributed by pull request ------
-- A contributed page holds no counts or percentages, so those columns are NULL on it and on its rows.
-- basis tells the screen which kind a page is. What shows, in order: computed exact, contributed exact, computed
-- wider, contributed wider. Wider means family with band NULL (all levels), then family NULL too (the whole company).
-- Reports with no family count only on the whole-company page.
CREATE TABLE loop (
  loop_id INTEGER PRIMARY KEY, cid INTEGER NOT NULL, family TEXT, band TEXT,
  basis TEXT NOT NULL CHECK (basis IN ('reports','contributed')),
  label TEXT NOT NULL,                                              -- what the page is for: the ladder's title for the level, else the family and band
  n_reports INTEGER, n_recent INTEGER,                              -- the reports behind the figures shown, all time and in the shape window
  confidence INTEGER CHECK (confidence IN (1, 2)),                  -- 1 early, in a tier that catalog/round-words.yaml marks early (under 20 reports); 2 solid
  rounds REAL,                                                      -- 'usually N rounds': the median among reports with 3 or more loop rounds, NULL when fewer than 5 have them
  scope TEXT NOT NULL CHECK (scope IN ('level', 'family', 'company')),  -- what the figures come from: this level, all levels of the family, or the whole company
  changed_on TEXT NOT NULL,
  n_level INTEGER,                                                  -- reports at exactly this company, family and band, so a widened page can say how few there were; NULL on a contributed page
  CHECK (family IS NOT NULL OR band IS NULL),
  CHECK (basis <> 'reports' OR (n_reports IS NOT NULL AND n_reports >= 5 AND n_recent IS NOT NULL AND confidence IS NOT NULL)),
  CHECK (basis <> 'contributed' OR (n_reports IS NULL AND n_recent IS NULL AND confidence IS NULL AND rounds IS NULL AND n_level IS NULL))
) STRICT;
CREATE UNIQUE INDEX loop_page ON loop(cid, COALESCE(family, ''), COALESCE(band, ''));  -- UNIQUE on the columns would let NULLs repeat
-- seen: the share of reports with any round that mention the stage (they do not add to 1, most reports describe part of the process).
-- minutes: the median of a report's stated minutes in the stage, over reports that state every round of it; NULL when fewer than 5 do.
CREATE TABLE loop_stage (loop_id INTEGER NOT NULL, pos INTEGER NOT NULL, stage TEXT NOT NULL, seen REAL, minutes INTEGER, PRIMARY KEY (loop_id, pos), UNIQUE (loop_id, stage)) STRICT, WITHOUT ROWID;
CREATE TABLE loop_round (
  loop_id INTEGER NOT NULL, stage TEXT NOT NULL, pos INTEGER NOT NULL, kind TEXT NOT NULL,
  per_loop REAL,                                                    -- rounds of this kind in a loop, on average over reports with 3 or more loop rounds (in another stage: over reports that have the stage). A round with several kinds counts once, under the first of: system-design, ai-assisted, debugging, machine-coding, implementation, lld, ml, sql, dsa, fundamentals, behavioural, other, resume
  minutes INTEGER,
  also TEXT NOT NULL DEFAULT '[]',                                  -- JSON array of round_kind ids
  named TEXT NOT NULL DEFAULT '[]',                                 -- JSON array of {"id": a named_round id, "n": a count}; no n on a contributed page
  PRIMARY KEY (loop_id, stage, pos)
) STRICT, WITHOUT ROWID;
CREATE TABLE loop_question (loop_id INTEGER NOT NULL, stage TEXT NOT NULL, kind TEXT NOT NULL, rid INTEGER NOT NULL, n INTEGER, PRIMARY KEY (loop_id, stage, kind, rid)) STRICT, WITHOUT ROWID;
CREATE TABLE loop_theme (loop_id INTEGER NOT NULL, theme_id TEXT NOT NULL, n INTEGER NOT NULL, PRIMARY KEY (loop_id, theme_id)) STRICT, WITHOUT ROWID;

-- feed: community posts only, the newest 300 --------------------------------------------------------
CREATE TABLE post (post_id INTEGER PRIMARY KEY, cid INTEGER, family TEXT, band TEXT, role TEXT, level TEXT, location TEXT, on_date TEXT, outcome TEXT, notes TEXT, name TEXT, helpful INTEGER NOT NULL DEFAULT 0, posted_at TEXT NOT NULL) STRICT;
CREATE TABLE post_round (post_id INTEGER NOT NULL, pos INTEGER NOT NULL, stage TEXT, kind TEXT, minutes INTEGER, notes TEXT, PRIMARY KEY (post_id, pos)) STRICT, WITHOUT ROWID;
CREATE TABLE post_question (post_id INTEGER NOT NULL, pos INTEGER NOT NULL, seq INTEGER NOT NULL, rid INTEGER, title TEXT, variant TEXT, PRIMARY KEY (post_id, pos, seq)) STRICT, WITHOUT ROWID;

-- made on the device, never in a shard -----------------------------------------------------------------
CREATE TABLE shard_state (name TEXT PRIMARY KEY, hash TEXT NOT NULL, applied_at TEXT NOT NULL) STRICT, WITHOUT ROWID;
CREATE VIRTUAL TABLE question_fts USING fts5(title, known_as, summary, topic_id, tokenize = "porter unicode61 remove_diacritics 2", content = 'question', content_rowid = 'rid', prefix = '2 3');
CREATE VIRTUAL TABLE company_fts USING fts5(name, aliases, tokenize = "unicode61 remove_diacritics 2", content = 'company', content_rowid = 'cid', prefix = '1 2 3');
