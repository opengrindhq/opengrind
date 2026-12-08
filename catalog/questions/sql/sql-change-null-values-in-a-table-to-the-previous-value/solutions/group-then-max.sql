WITH grouped AS (
  SELECT check_no, oil_level,
         COUNT(oil_level) OVER (ORDER BY check_no ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS reading_no
  FROM lamp_checks
)
SELECT check_no, MAX(oil_level) OVER (PARTITION BY reading_no) AS filled_level
FROM grouped
ORDER BY check_no;
