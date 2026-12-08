WITH viewers AS (
  SELECT DISTINCT visitor FROM kiln_shop_events WHERE step = 'view'
),
carters AS (
  SELECT DISTINCT visitor FROM kiln_shop_events WHERE step = 'cart'
),
buyers AS (
  SELECT DISTINCT visitor FROM kiln_shop_events WHERE step = 'buy'
),
counts AS (
  SELECT 'view' AS step, 1 AS step_no, (SELECT COUNT(*) FROM viewers) AS users
  UNION ALL
  SELECT 'cart', 2, (SELECT COUNT(*) FROM carters)
  UNION ALL
  SELECT 'buy', 3, (SELECT COUNT(*) FROM buyers)
)
SELECT step, users,
  CASE
    WHEN step_no = 1 THEN NULL
    WHEN LAG(users) OVER (ORDER BY step_no) = 0 THEN NULL
    ELSE ROUND(1.0 * users / LAG(users) OVER (ORDER BY step_no), 2)
  END AS conversion
FROM counts
ORDER BY step_no;
