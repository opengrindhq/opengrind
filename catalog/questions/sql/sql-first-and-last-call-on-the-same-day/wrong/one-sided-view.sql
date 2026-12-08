WITH ranked AS (
  SELECT caller_id AS user_id, callee_id AS other_id, date(placed_at) AS call_day,
         ROW_NUMBER() OVER (PARTITION BY caller_id, date(placed_at) ORDER BY placed_at ASC) AS rn_first,
         ROW_NUMBER() OVER (PARTITION BY caller_id, date(placed_at) ORDER BY placed_at DESC) AS rn_last
  FROM call_log
),
ends AS (
  SELECT user_id, call_day,
         MAX(CASE WHEN rn_first = 1 THEN other_id END) AS first_other,
         MAX(CASE WHEN rn_last = 1 THEN other_id END) AS last_other
  FROM ranked
  GROUP BY user_id, call_day
)
SELECT DISTINCT user_id
FROM ends
WHERE first_other = last_other;
