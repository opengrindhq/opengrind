-- evidence.db: the optional counted facts the Publisher reads besides the community database.
-- These tables are all it can hold. Each text cell has to pass a CHECK that a sentence, a link or a day can't pass,
-- and an id not in the catalog is left out, so it never reaches a shard. Nothing is finer than a month. A tag has
-- a recency window and a frequency band, never a number.
-- report_key is an opaque id that joins a report's rows inside this file, and it never reaches a shard.
-- A file is a whole database. The file on disk: see evidenceFile in publisher.json.
PRAGMA application_id = 1330070870;
PRAGMA user_version = 1;

CREATE TABLE e_report (
  report_key TEXT PRIMARY KEY CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  company_id TEXT NOT NULL CHECK (length(company_id) BETWEEN 1 AND 120 AND company_id NOT GLOB '*[^a-z0-9-]*'),
  family TEXT CHECK (length(family) BETWEEN 1 AND 40 AND family NOT GLOB '*[^a-z0-9-]*'),
  band TEXT CHECK (band IN ('intern','entry','mid','senior','staff','principal')),
  campus INTEGER NOT NULL DEFAULT 0 CHECK (campus IN (0, 1)),
  on_month TEXT CHECK (on_month GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(on_month, 6) BETWEEN '01' AND '12'),
  outcome TEXT CHECK (outcome IN ('offer','rejected','waiting','withdrew'))
) STRICT, WITHOUT ROWID;
CREATE TABLE e_round (
  report_key TEXT NOT NULL CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  pos INTEGER NOT NULL,
  stage TEXT NOT NULL CHECK (length(stage) BETWEEN 1 AND 40 AND stage NOT GLOB '*[^a-z0-9-]*'),
  minutes INTEGER CHECK (minutes BETWEEN 1 AND 600),
  named TEXT CHECK (length(named) BETWEEN 1 AND 40 AND named NOT GLOB '*[^a-z0-9-]*'),
  PRIMARY KEY (report_key, pos)
) STRICT, WITHOUT ROWID;
CREATE TABLE e_round_kind (
  report_key TEXT NOT NULL CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  pos INTEGER NOT NULL,
  kind TEXT NOT NULL CHECK (length(kind) BETWEEN 1 AND 40 AND kind NOT GLOB '*[^a-z0-9-]*'),
  PRIMARY KEY (report_key, pos, kind)
) STRICT, WITHOUT ROWID;
-- The format a report describes for a round of kind ai-assisted: the three formats a company can run, and a row only where the report says which.
-- A file made before this table has none, and the Publisher reads it as no format named.
CREATE TABLE e_round_codebase (
  report_key TEXT NOT NULL CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  pos INTEGER NOT NULL,
  format TEXT NOT NULL CHECK (format IN ('inherited-project','code-reading','assessment')),
  PRIMARY KEY (report_key, pos)
) STRICT, WITHOUT ROWID;
CREATE TABLE e_sighting (
  report_key TEXT NOT NULL CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  pos INTEGER,
  question_id TEXT NOT NULL CHECK (length(question_id) BETWEEN 1 AND 120 AND question_id NOT GLOB '*[^a-z0-9-]*'),
  kind TEXT NOT NULL CHECK (length(kind) BETWEEN 1 AND 40 AND kind NOT GLOB '*[^a-z0-9-]*'),
  on_month TEXT NOT NULL CHECK (on_month GLOB '[0-9][0-9][0-9][0-9]-[01][0-9]' AND substr(on_month, 6) BETWEEN '01' AND '12'),
  vague INTEGER NOT NULL DEFAULT 0 CHECK (vague IN (0, 1))
) STRICT;
CREATE UNIQUE INDEX e_sighting_once ON e_sighting(report_key, COALESCE(pos, -1), question_id);  -- so counts can't double
CREATE TABLE e_theme (
  report_key TEXT NOT NULL CHECK (length(report_key) = 32 AND report_key NOT GLOB '*[^0-9a-f]*'),
  pos INTEGER,
  theme_id TEXT NOT NULL CHECK (length(theme_id) BETWEEN 1 AND 40 AND theme_id NOT GLOB '*[^a-z0-9-]*')
) STRICT;
CREATE UNIQUE INDEX e_theme_once ON e_theme(report_key, COALESCE(pos, -1), theme_id);
CREATE TABLE e_tag (
  company_id TEXT NOT NULL CHECK (length(company_id) BETWEEN 1 AND 120 AND company_id NOT GLOB '*[^a-z0-9-]*'),
  question_id TEXT NOT NULL CHECK (length(question_id) BETWEEN 1 AND 120 AND question_id NOT GLOB '*[^a-z0-9-]*'),
  window TEXT CHECK (window IN ('30d','3mo','6mo','older','any')),
  band TEXT CHECK (band IN ('high','medium','low')),
  PRIMARY KEY (company_id, question_id)
) STRICT, WITHOUT ROWID;
