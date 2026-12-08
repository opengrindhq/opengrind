CREATE TABLE dna_samples (
  sample_id  INTEGER PRIMARY KEY,
  sequence   TEXT NOT NULL      -- letters as stored; matching is case-sensitive; may be empty
);
