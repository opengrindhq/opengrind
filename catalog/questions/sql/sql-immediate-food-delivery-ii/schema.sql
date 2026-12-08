CREATE TABLE laundry_jobs (
  job_id      INTEGER PRIMARY KEY,
  client_id   INTEGER NOT NULL,   -- the client who booked the job
  booked_on   TEXT NOT NULL,      -- day the job was booked, 'YYYY-MM-DD'
  returned_on TEXT NOT NULL       -- day the job was handed back, 'YYYY-MM-DD'
);
