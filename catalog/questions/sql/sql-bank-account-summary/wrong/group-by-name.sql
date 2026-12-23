SELECT holder_name, closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit
               + SUM(CASE WHEN t.to_wallet = w.wallet_id THEN t.amount ELSE 0 END)
               - SUM(CASE WHEN t.from_wallet = w.wallet_id THEN t.amount ELSE 0 END), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN transfers t ON t.to_wallet = w.wallet_id OR t.from_wallet = w.wallet_id
  GROUP BY w.holder_name
) x
ORDER BY holder_name, closing_balance;
