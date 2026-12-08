WITH sides AS (
  SELECT caller_id AS user_id, callee_id AS other_id, placed_at FROM call_log
  UNION ALL
  SELECT callee_id, caller_id, placed_at FROM call_log
),
ranked AS (
  SELECT user_id, other_id, date(placed_at) AS call_day,
         ROW_NUMBER() OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at ASC) AS rn_first,
         ROW_NUMBER() OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at DESC) AS rn_last
  FROM sides
),
ends AS (
  SELECT user_id, call_day, COUNT(*) AS n_calls,
         MAX(CASE WHEN rn_first = 1 THEN other_id END) AS first_other,
         MAX(CASE WHEN rn_last = 1 THEN other_id END) AS last_other
  FROM ranked
  GROUP BY user_id, call_day
)
SELECT DISTINCT user_id
FROM ends
WHERE first_other = last_other AND n_calls > 1;
