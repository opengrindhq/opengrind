WITH per_job AS (
  SELECT job_id, MAX(copies) AS largest_copies, AVG(copies) AS avg_copies
  FROM print_lines
  GROUP BY job_id
),
best AS (
  SELECT MAX(avg_copies) AS best_avg
  FROM per_job
  WHERE job_id IN (SELECT job_id FROM print_lines GROUP BY job_id HAVING COUNT(*) > 1)
)
SELECT p.job_id, p.largest_copies
FROM per_job p CROSS JOIN best
WHERE p.largest_copies > best.best_avg
ORDER BY p.job_id;
