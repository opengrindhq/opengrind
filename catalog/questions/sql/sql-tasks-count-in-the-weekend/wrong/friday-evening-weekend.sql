SELECT COUNT(CASE WHEN strftime('%w', submitted_at) IN ('0', '6')
                    OR (strftime('%w', submitted_at) = '5' AND time(submitted_at) >= '18:00:00') THEN 1 END) AS weekend_tasks,
       COUNT(CASE WHEN NOT (strftime('%w', submitted_at) IN ('0', '6')
                    OR (strftime('%w', submitted_at) = '5' AND time(submitted_at) >= '18:00:00')) THEN 1 END) AS working_tasks
FROM repair_jobs;
