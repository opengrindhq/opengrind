WITH RECURSIVE days(day) AS (
  SELECT MIN(served_on) FROM bistro_bills
  UNION ALL
  SELECT date(day, '+1 day')
  FROM days
  WHERE day < (SELECT MAX(served_on) FROM bistro_bills)
),
takings AS (
  SELECT served_on AS day, SUM(amount_paid) AS total
  FROM bistro_bills
  GROUP BY served_on
),
run AS (
  SELECT days.day,
         SUM(COALESCE(takings.total, 0)) OVER (
           ORDER BY days.day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_total,
         COUNT(*) OVER (
           ORDER BY days.day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_count
  FROM days
  LEFT JOIN takings ON takings.day = days.day
)
SELECT day AS served_day,
       ROUND(seven_total, 2) AS seven_day_total,
       ROUND(seven_total / 7.0, 2) AS seven_day_average
FROM run
WHERE seven_count = 7
  AND day IN (SELECT served_on FROM bistro_bills)
ORDER BY day;
