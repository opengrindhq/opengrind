WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(j.join_id) AS n
  FROM reading_circles c
  LEFT JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
)
SELECT circle_name
FROM counts
WHERE n > (SELECT MIN(n) FROM counts)
  AND n < (SELECT MAX(n) FROM counts);
