WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(*) AS n
  FROM reading_circles c
  JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
)
SELECT circle_name
FROM counts
WHERE circle_name NOT IN (SELECT circle_name FROM counts ORDER BY n DESC LIMIT 1)
  AND circle_name NOT IN (SELECT circle_name FROM counts ORDER BY n ASC LIMIT 1);
