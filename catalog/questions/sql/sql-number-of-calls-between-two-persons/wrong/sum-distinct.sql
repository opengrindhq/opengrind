WITH pairs AS (
  SELECT MIN(dialled_by, reached) AS person_a,
         MAX(dialled_by, reached) AS person_b,
         seconds
  FROM intercom_calls
)
SELECT person_a, person_b, COUNT(*) AS call_count, SUM(DISTINCT seconds) AS total_seconds
FROM pairs
GROUP BY person_a, person_b
ORDER BY person_a, person_b;
