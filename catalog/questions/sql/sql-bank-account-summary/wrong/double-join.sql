SELECT holder_name, closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + COALESCE(SUM(r.amount), 0) - COALESCE(SUM(s.amount), 0), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN transfers s ON s.from_wallet = w.wallet_id
  LEFT JOIN transfers r ON r.to_wallet = w.wallet_id
  GROUP BY w.wallet_id, w.holder_name, w.opening_credit
) x
ORDER BY holder_name, closing_balance;
