WITH staged AS (
  SELECT strftime('%Y-%m', charged_at) AS month, card_country, amount, status
  FROM ferry_charges
)
SELECT month,
       card_country,
       COUNT(*) AS transactions,
       SUM(CASE WHEN status = 'approved' THEN 1 ELSE 0 END) AS approved_count,
       ROUND(SUM(amount), 2) AS total_amount,
       ROUND(SUM(CASE WHEN status = 'approved' THEN amount ELSE 0 END), 2) AS approved_amount
FROM staged
GROUP BY month, card_country
ORDER BY month, card_country;
