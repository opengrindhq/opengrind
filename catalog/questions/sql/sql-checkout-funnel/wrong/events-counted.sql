WITH firsts AS (
  SELECT visitor, at AS view_at
  FROM kiln_shop_events
  WHERE step = 'view'
),
carts AS (
  SELECT f.visitor, f.view_at, MIN(e.at) AS cart_at
  FROM firsts f
  JOIN kiln_shop_events e
    ON e.visitor = f.visitor AND e.step = 'cart' AND e.at > f.view_at
  GROUP BY f.visitor, f.view_at
),
buys AS (
  SELECT c.visitor, c.view_at, MIN(e.at) AS buy_at
  FROM carts c
  JOIN kiln_shop_events e
    ON e.visitor = c.visitor AND e.step = 'buy' AND e.at > c.cart_at
  GROUP BY c.visitor, c.view_at
),
counts AS (
  SELECT 'view' AS step, 1 AS step_no, (SELECT COUNT(*) FROM firsts) AS users
  UNION ALL
  SELECT 'cart', 2, (SELECT COUNT(*) FROM carts)
  UNION ALL
  SELECT 'buy', 3, (SELECT COUNT(*) FROM buys)
)
SELECT step, users,
  CASE
    WHEN step_no = 1 THEN NULL
    WHEN LAG(users) OVER (ORDER BY step_no) = 0 THEN NULL
    ELSE ROUND(1.0 * users / LAG(users) OVER (ORDER BY step_no), 2)
  END AS conversion
FROM counts
ORDER BY step_no;
