CREATE TABLE result_ratings (
  hit_id  INTEGER PRIMARY KEY,
  phrase  TEXT NOT NULL,     -- the word or words the customer typed, in lowercase
  slot    INTEGER NOT NULL,  -- where the result was shown; 1 is the top
  stars   INTEGER NOT NULL   -- the rating the customer gave, from 1 to 5
);
