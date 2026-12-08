WITH sides AS (
  SELECT caller_id AS user_id, callee_id AS other_id, placed_at FROM call_log
  UNION ALL
  SELECT callee_id, caller_id, placed_at FROM call_log
),
picks AS (
  SELECT user_id,
         FIRST_VALUE(other_id) OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at
           ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS first_other,
         LAST_VALUE(other_id) OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at
           ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_other
  FROM sides
)
SELECT DISTINCT user_id
FROM picks
WHERE first_other = last_other;
