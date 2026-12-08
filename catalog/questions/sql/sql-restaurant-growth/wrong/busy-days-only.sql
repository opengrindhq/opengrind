WITH takings AS (
  SELECT served_on AS served_day, SUM(amount_paid) AS total
  FROM bistro_bills
  GROUP BY served_on
),
run AS (
  SELECT served_day,
         SUM(total) OVER (
           ORDER BY served_day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_total,
         COUNT(*) OVER (
           ORDER BY served_day ROWS BETWEEN 6 PRECEDING AND CURRENT ROW) AS seven_count
  FROM takings
)
SELECT served_day,
       ROUND(seven_total, 2) AS seven_day_total,
       ROUND(seven_total / 7.0, 2) AS seven_day_average
FROM run
WHERE seven_count = 7
ORDER BY served_day;
