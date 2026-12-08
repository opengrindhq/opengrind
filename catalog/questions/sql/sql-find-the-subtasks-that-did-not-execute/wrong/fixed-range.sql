WITH RECURSIVE slots(job_code, step_number) AS (
  SELECT job_code, 1 FROM workshop_jobs
  UNION ALL
  SELECT s.job_code, s.step_number + 1 FROM slots s WHERE s.step_number < 5
)
SELECT s.job_code AS job_code, s.step_number AS step_number
FROM slots s
WHERE s.step_number <= (SELECT step_count FROM workshop_jobs j WHERE j.job_code = s.job_code)
  AND NOT EXISTS (
    SELECT 1 FROM step_entries e
    WHERE e.job_code = s.job_code AND e.step_number = s.step_number
  )
ORDER BY s.job_code, s.step_number;
