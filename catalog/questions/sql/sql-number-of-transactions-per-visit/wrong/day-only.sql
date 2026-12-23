WITH RECURSIVE sale_counts AS (
  SELECT sale_day, COUNT(*) AS n
  FROM shop_sales
  GROUP BY sale_day
),
per_visit AS (
  SELECT c.checkin_id, COALESCE(s.n, 0) AS n
  FROM checkins c
  LEFT JOIN sale_counts s ON s.sale_day = c.visit_day
),
histogram AS (
  SELECT n, COUNT(*) AS visits
  FROM per_visit
  GROUP BY n
),
counts(k) AS (
  SELECT 0 WHERE EXISTS (SELECT 1 FROM checkins)
  UNION ALL
  SELECT k + 1 FROM counts
  WHERE k < (SELECT MAX(n) FROM per_visit)
)
SELECT counts.k AS sales_count, COALESCE(histogram.visits, 0) AS visit_count
FROM counts
LEFT JOIN histogram ON histogram.n = counts.k
ORDER BY counts.k;
