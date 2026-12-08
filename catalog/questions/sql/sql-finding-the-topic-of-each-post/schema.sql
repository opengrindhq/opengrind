CREATE TABLE topic_words (
  topic_id INTEGER NOT NULL,   -- the topic this keyword belongs to
  word     TEXT NOT NULL,      -- one keyword: a single word with no spaces, in any letter case
  PRIMARY KEY (topic_id, word)
);

CREATE TABLE bulletin_posts (
  post_id INTEGER PRIMARY KEY,
  body    TEXT NOT NULL       -- the free text of the post
);
