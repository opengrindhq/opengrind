WITH daily AS (
  SELECT member_code, paid_on AS day, SUM(amount) AS total
  FROM studio_payments
  GROUP BY member_code, paid_on
),
compared AS (
  SELECT member_code, day, total,
         LAG(day) OVER (PARTITION BY member_code ORDER BY day) AS prev_day,
         LAG(total) OVER (PARTITION BY member_code ORDER BY day) AS prev_total
  FROM daily
),
marked AS (
  SELECT member_code, day,
         CASE WHEN prev_day = date(day, '-1 day') AND total >= prev_total THEN 0 ELSE 1 END AS starts_run
  FROM compared
),
numbered AS (
  SELECT member_code, day,
         SUM(starts_run) OVER (PARTITION BY member_code ORDER BY day
                               ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS run_no
  FROM marked
)
SELECT member_code, MIN(day) AS run_start, MAX(day) AS run_end
FROM numbered
GROUP BY member_code, run_no
HAVING COUNT(*) >= 3
ORDER BY member_code, run_start;
