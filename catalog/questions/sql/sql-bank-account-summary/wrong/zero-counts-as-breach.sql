WITH sent AS (
  SELECT from_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY from_wallet
),
received AS (
  SELECT to_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY to_wallet
),
balances AS (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + COALESCE(r.total, 0) - COALESCE(s.total, 0), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN sent s ON s.wallet_id = w.wallet_id
  LEFT JOIN received r ON r.wallet_id = w.wallet_id
)
SELECT holder_name,
       closing_balance,
       CASE WHEN closing_balance <= 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM balances
ORDER BY holder_name, closing_balance;
