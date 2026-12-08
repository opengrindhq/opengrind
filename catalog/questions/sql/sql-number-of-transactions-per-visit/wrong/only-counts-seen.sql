WITH sale_counts AS (
  SELECT member_code, sale_day, COUNT(*) AS n
  FROM shop_sales
  GROUP BY member_code, sale_day
),
per_visit AS (
  SELECT c.checkin_id, COALESCE(s.n, 0) AS n
  FROM checkins c
  LEFT JOIN sale_counts s
    ON s.member_code = c.member_code AND s.sale_day = c.visit_day
)
SELECT n AS sales_count, COUNT(*) AS visit_count
FROM per_visit
GROUP BY n
ORDER BY n;
