CREATE TABLE yard_workers (
  worker_no   INTEGER PRIMARY KEY,
  worker_name TEXT NOT NULL,
  weekly_pay  INTEGER NOT NULL   -- whole pounds a week; workers with equal pay share a band
);
