SELECT DISTINCT pupil, subject
FROM (
  SELECT pupil, subject,
         FIRST_VALUE(score) OVER (PARTITION BY pupil, subject ORDER BY sat_on ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS first_score,
         LAST_VALUE(score) OVER (PARTITION BY pupil, subject ORDER BY sat_on ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_score,
         COUNT(*) OVER (PARTITION BY pupil, subject) AS exams
  FROM mock_results
) t
WHERE exams >= 2 AND last_score > first_score
ORDER BY pupil, subject;
