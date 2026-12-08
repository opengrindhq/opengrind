CREATE TABLE applicants (
  applicant_id INTEGER PRIMARY KEY,
  grade        TEXT NOT NULL,      -- 'senior' or 'junior'
  salary       INTEGER NOT NULL    -- whole pounds the candidate would cost
);
