SELECT COUNT(CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 1 END) AS weekend_tasks,
       COUNT(CASE WHEN strftime('%w', submitted_at) NOT IN ('0', '6') THEN 1 END) AS working_tasks
FROM repair_jobs;
