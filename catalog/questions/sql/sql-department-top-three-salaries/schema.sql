CREATE TABLE branches (
  branch_id   INTEGER PRIMARY KEY,
  branch_name TEXT NOT NULL UNIQUE
);

CREATE TABLE librarians (
  librarian_id INTEGER PRIMARY KEY,
  full_name    TEXT NOT NULL,
  branch_id    INTEGER NOT NULL,  -- the branch where this librarian works
  annual_pay   INTEGER NOT NULL   -- yearly pay in whole pounds
);
