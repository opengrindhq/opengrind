WITH RECURSIVE slots(job_code, step_number) AS (
  SELECT job_code, 1 FROM workshop_jobs WHERE step_count >= 1
  UNION ALL
  SELECT s.job_code, s.step_number + 1
  FROM slots s
  JOIN workshop_jobs j ON j.job_code = s.job_code
  WHERE s.step_number < j.step_count
)
SELECT s.job_code AS job_code, s.step_number AS step_number
FROM slots s
WHERE NOT EXISTS (
  SELECT 1 FROM step_entries e
  WHERE e.job_code = s.job_code AND e.step_number = s.step_number
)
ORDER BY s.job_code, s.step_number;
