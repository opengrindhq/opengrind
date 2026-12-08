SELECT COUNT(CASE WHEN (CAST(substr(submitted_at, 9, 2) AS INTEGER) - 1) % 7 IN (2, 3) THEN 1 END) AS weekend_tasks,
       COUNT(CASE WHEN (CAST(substr(submitted_at, 9, 2) AS INTEGER) - 1) % 7 NOT IN (2, 3) THEN 1 END) AS working_tasks
FROM repair_jobs;
