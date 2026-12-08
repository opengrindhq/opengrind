SELECT e.job_code AS job_code, e.step_number + 1 AS step_number
FROM step_entries e
JOIN workshop_jobs j ON j.job_code = e.job_code
WHERE e.step_number + 1 <= j.step_count
  AND NOT EXISTS (
    SELECT 1 FROM step_entries f
    WHERE f.job_code = e.job_code AND f.step_number = e.step_number + 1
  )
ORDER BY job_code, step_number;
