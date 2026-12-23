WITH compared AS (
  SELECT member_code, payment_id, paid_on AS day, amount,
         LAG(paid_on) OVER (PARTITION BY member_code ORDER BY paid_on, payment_id) AS prev_day,
         LAG(amount) OVER (PARTITION BY member_code ORDER BY paid_on, payment_id) AS prev_amount
  FROM studio_payments
),
marked AS (
  SELECT member_code, payment_id, day,
         CASE WHEN prev_day = date(day, '-1 day') AND amount > prev_amount THEN 0 ELSE 1 END AS starts_run
  FROM compared
),
numbered AS (
  SELECT member_code, day,
         SUM(starts_run) OVER (PARTITION BY member_code ORDER BY day, payment_id
                               ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS run_no
  FROM marked
)
SELECT member_code, MIN(day) AS run_start, MAX(day) AS run_end
FROM numbered
GROUP BY member_code, run_no
HAVING COUNT(*) >= 3
ORDER BY member_code, run_start;
