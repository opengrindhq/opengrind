WITH movements AS (
  SELECT to_wallet AS wallet_id, amount AS delta FROM transfers
  UNION ALL
  SELECT from_wallet AS wallet_id, -amount AS delta FROM transfers
),
net AS (
  SELECT wallet_id, SUM(delta) AS net_total
  FROM movements
  GROUP BY wallet_id
),
balances AS (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + COALESCE(n.net_total, 0), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN net n ON n.wallet_id = w.wallet_id
)
SELECT holder_name,
       closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM balances
ORDER BY holder_name, closing_balance;
