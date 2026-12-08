WITH sent AS (
  SELECT from_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY from_wallet
),
received AS (
  SELECT to_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY to_wallet
)
SELECT holder_name, closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + r.total - s.total, 2) AS closing_balance
  FROM wallets w
  LEFT JOIN sent s ON s.wallet_id = w.wallet_id
  LEFT JOIN received r ON r.wallet_id = w.wallet_id
) x
ORDER BY holder_name, closing_balance;
