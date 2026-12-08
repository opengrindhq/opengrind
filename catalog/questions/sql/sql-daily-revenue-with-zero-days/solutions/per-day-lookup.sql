WITH RECURSIVE days(sale_day) AS (
  SELECT MIN(sold_on) FROM ferry_tickets
  UNION ALL
  SELECT date(sale_day, '+1 day')
  FROM days
  WHERE sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
)
SELECT days.sale_day AS sale_day,
       ROUND(COALESCE((SELECT SUM(t.price)
                       FROM ferry_tickets t
                       WHERE t.sold_on = days.sale_day), 0), 2) AS revenue
FROM days
WHERE days.sale_day IS NOT NULL
ORDER BY days.sale_day;
