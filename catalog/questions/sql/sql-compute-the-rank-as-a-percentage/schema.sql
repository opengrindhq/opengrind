CREATE TABLE choir_auditions (
  audition_id INTEGER PRIMARY KEY,
  voice_part  TEXT NOT NULL,     -- the voice part the singer auditioned for, such as 'alto'
  singer      TEXT NOT NULL,     -- the singer's name; names can repeat
  score       INTEGER NOT NULL   -- whole-number audition score
);
