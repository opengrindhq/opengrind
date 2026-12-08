WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(*) AS n
  FROM reading_circles c
  JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
),
bounds AS (
  SELECT circle_name, n,
         MIN(n) OVER () AS lowest,
         MAX(n) OVER () AS highest
  FROM counts
)
SELECT circle_name
FROM bounds
WHERE n > lowest AND n < highest;
