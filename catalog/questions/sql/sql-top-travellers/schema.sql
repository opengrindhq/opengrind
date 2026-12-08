CREATE TABLE pass_holders (
  holder_id   INTEGER PRIMARY KEY,
  holder_name TEXT NOT NULL      -- name printed on the pass; not unique
);

CREATE TABLE journeys (
  journey_id INTEGER PRIMARY KEY,
  holder_id  INTEGER NOT NULL,   -- the pass holder who made the journey
  km         REAL NOT NULL       -- distance of this journey in kilometres
);
