WITH RECURSIVE days(sale_day) AS (
  SELECT MIN(sold_on) FROM ferry_tickets
  UNION ALL
  SELECT date(sale_day, '+1 day')
  FROM days
  WHERE sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
),
takings AS (
  SELECT sold_on AS sale_day, SUM(price) AS total
  FROM ferry_tickets
  GROUP BY sold_on
)
SELECT days.sale_day AS sale_day,
       ROUND(COALESCE(takings.total, 0), 2) AS revenue
FROM days
LEFT JOIN takings ON takings.sale_day = days.sale_day
WHERE days.sale_day IS NOT NULL
  AND days.sale_day < (SELECT MAX(sold_on) FROM ferry_tickets)
ORDER BY days.sale_day;
