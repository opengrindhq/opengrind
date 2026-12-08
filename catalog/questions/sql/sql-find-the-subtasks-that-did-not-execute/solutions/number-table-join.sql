WITH RECURSIVE numbers(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM numbers WHERE n < (SELECT MAX(step_count) FROM workshop_jobs)
)
SELECT j.job_code AS job_code, numbers.n AS step_number
FROM workshop_jobs j
JOIN numbers ON numbers.n <= j.step_count
LEFT JOIN step_entries e ON e.job_code = j.job_code AND e.step_number = numbers.n
WHERE e.entry_id IS NULL
ORDER BY j.job_code, numbers.n;
