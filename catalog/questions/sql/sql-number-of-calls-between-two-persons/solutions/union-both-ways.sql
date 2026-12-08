WITH one_way AS (
  SELECT dialled_by AS person_a, reached AS person_b, seconds
  FROM intercom_calls
  WHERE dialled_by < reached
  UNION ALL
  SELECT reached AS person_a, dialled_by AS person_b, seconds
  FROM intercom_calls
  WHERE reached < dialled_by
)
SELECT person_a, person_b, COUNT(*) AS call_count, SUM(seconds) AS total_seconds
FROM one_way
GROUP BY person_a, person_b
ORDER BY person_a, person_b;
