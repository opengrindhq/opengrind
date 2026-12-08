WITH RECURSIVE sale_counts AS (
  SELECT member_code, sale_day, COUNT(*) AS n
  FROM shop_sales
  GROUP BY member_code, sale_day
),
checkin_days AS (
  SELECT DISTINCT member_code, visit_day
  FROM checkins
),
per_visit AS (
  SELECT d.member_code, d.visit_day, COALESCE(s.n, 0) AS n
  FROM checkin_days d
  LEFT JOIN sale_counts s
    ON s.member_code = d.member_code AND s.sale_day = d.visit_day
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
