WITH tagged AS (
  SELECT CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 'weekend' ELSE 'working' END AS kind
  FROM repair_jobs
)
SELECT (SELECT COUNT(*) FROM tagged WHERE kind = 'weekend') AS weekend_tasks,
       (SELECT COUNT(*) FROM tagged WHERE kind = 'working') AS working_tasks;
