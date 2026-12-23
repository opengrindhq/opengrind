WITH firsts AS (
  SELECT visitor,
    MIN(CASE WHEN step = 'view' THEN at END) AS view_at,
    MIN(CASE WHEN step = 'cart' THEN at END) AS cart_at,
    MIN(CASE WHEN step = 'buy' THEN at END) AS buy_at
  FROM kiln_shop_events
  GROUP BY visitor
),
counts AS (
  SELECT 'view' AS step, 1 AS step_no,
    (SELECT COUNT(*) FROM firsts WHERE view_at IS NOT NULL) AS users
  UNION ALL
  SELECT 'cart', 2, (SELECT COUNT(*) FROM firsts WHERE cart_at > view_at)
  UNION ALL
  SELECT 'buy', 3, (SELECT COUNT(*) FROM firsts WHERE cart_at > view_at AND buy_at > cart_at)
)
SELECT step, users,
  CASE
    WHEN step_no = 1 THEN NULL
    WHEN LAG(users) OVER (ORDER BY step_no) = 0 THEN NULL
    ELSE ROUND(1.0 * users / LAG(users) OVER (ORDER BY step_no), 2)
  END AS conversion
FROM counts
ORDER BY step_no;
