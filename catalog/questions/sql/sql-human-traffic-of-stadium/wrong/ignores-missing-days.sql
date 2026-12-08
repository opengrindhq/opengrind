WITH numbered AS (
  SELECT day_no, on_date, visitors,
         ROW_NUMBER() OVER (ORDER BY day_no) AS pos
  FROM reading_room_log
),
hot AS (
  SELECT day_no, on_date, visitors,
         pos - ROW_NUMBER() OVER (ORDER BY pos) AS run_key
  FROM numbered
  WHERE visitors >= 100
),
long_runs AS (
  SELECT run_key
  FROM hot
  GROUP BY run_key
  HAVING COUNT(*) >= 3
)
SELECT hot.day_no, hot.on_date, hot.visitors
FROM hot
JOIN long_runs USING (run_key)
ORDER BY hot.day_no;
