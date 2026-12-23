WITH firsts AS (
  SELECT visitor, MIN(at) AS view_at
  FROM kiln_shop_events
  WHERE step = 'view'
  GROUP BY visitor
),
carts AS (
  SELECT f.visitor, MIN(e.at) AS cart_at
  FROM firsts f
  JOIN kiln_shop_events e
    ON e.visitor = f.visitor AND e.step = 'cart' AND e.at > f.view_at
  GROUP BY f.visitor
),
buys AS (
  SELECT c.visitor, MIN(e.at) AS buy_at
  FROM carts c
  JOIN kiln_shop_events e
    ON e.visitor = c.visitor AND e.step = 'buy' AND e.at > c.cart_at
  GROUP BY c.visitor
),
reached AS (
  SELECT 'view' AS step, 1 AS step_no, visitor FROM firsts
  UNION ALL
  SELECT 'cart', 2, visitor FROM carts
  UNION ALL
  SELECT 'buy', 3, visitor FROM buys
),
counts AS (
  SELECT step, step_no, COUNT(*) AS users
  FROM reached
  GROUP BY step, step_no
)
SELECT step, users,
  CASE
    WHEN step_no = 1 THEN NULL
    WHEN LAG(users) OVER (ORDER BY step_no) = 0 THEN NULL
    ELSE ROUND(1.0 * users / LAG(users) OVER (ORDER BY step_no), 2)
  END AS conversion
FROM counts
ORDER BY step_no;
