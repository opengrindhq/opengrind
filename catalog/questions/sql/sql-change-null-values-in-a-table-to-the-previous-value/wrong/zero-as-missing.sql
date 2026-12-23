WITH grouped AS (
  SELECT check_no, NULLIF(oil_level, 0) AS level,
         COUNT(NULLIF(oil_level, 0)) OVER (ORDER BY check_no ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS reading_no
  FROM lamp_checks
)
SELECT check_no, MAX(level) OVER (PARTITION BY reading_no) AS filled_level
FROM grouped
ORDER BY check_no;
