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
WHERE s.step_number NOT IN (SELECT e.step_number FROM step_entries e)
ORDER BY s.job_code, s.step_number;
