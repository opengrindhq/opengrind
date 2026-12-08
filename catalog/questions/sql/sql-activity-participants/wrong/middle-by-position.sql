WITH counts AS (
  SELECT c.circle_name AS circle_name, COUNT(*) AS n
  FROM reading_circles c
  JOIN circle_joins j ON j.circle_name = c.circle_name
  GROUP BY c.circle_name
),
ranked AS (
  SELECT circle_name,
         ROW_NUMBER() OVER (ORDER BY n ASC) AS from_low,
         ROW_NUMBER() OVER (ORDER BY n DESC) AS from_high
  FROM counts
)
SELECT circle_name
FROM ranked
WHERE from_low > 1 AND from_high > 1;
