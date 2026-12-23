SELECT SUM(CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 1 ELSE 0 END) AS weekend_tasks,
       SUM(CASE WHEN strftime('%w', submitted_at) NOT IN ('0', '6') THEN 1 ELSE 0 END) AS working_tasks
FROM repair_jobs;
