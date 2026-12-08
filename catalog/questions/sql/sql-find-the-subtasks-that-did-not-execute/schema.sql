CREATE TABLE workshop_jobs (
  job_code   TEXT PRIMARY KEY,     -- short code for the job, unique
  label      TEXT NOT NULL,        -- name of the job on the floor
  step_count INTEGER NOT NULL      -- how many steps the job has; 0 means none
);

CREATE TABLE step_entries (
  entry_id    INTEGER PRIMARY KEY,
  job_code    TEXT NOT NULL,       -- the job the step belongs to
  step_number INTEGER NOT NULL,    -- which step ran, counted from 1
  logged_at   TEXT NOT NULL        -- 'YYYY-MM-DD HH:MM:SS'
);
