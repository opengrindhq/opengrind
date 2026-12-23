WITH ranked AS (
  SELECT pupil, subject, score,
         ROW_NUMBER() OVER (PARTITION BY pupil, subject ORDER BY result_id ASC) AS from_start,
         ROW_NUMBER() OVER (PARTITION BY pupil, subject ORDER BY result_id DESC) AS from_end,
         COUNT(*) OVER (PARTITION BY pupil, subject) AS exams
  FROM mock_results
),
ends AS (
  SELECT pupil, subject,
         MAX(CASE WHEN from_start = 1 THEN score END) AS first_score,
         MAX(CASE WHEN from_end = 1 THEN score END) AS last_score,
         MAX(exams) AS exams
  FROM ranked
  GROUP BY pupil, subject
)
SELECT pupil, subject
FROM ends
WHERE exams >= 2 AND last_score > first_score
ORDER BY pupil, subject;
