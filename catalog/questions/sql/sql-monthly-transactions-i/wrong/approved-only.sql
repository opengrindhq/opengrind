SELECT strftime('%Y-%m', charged_at) AS month,
       card_country,
       COUNT(*) AS transactions,
       COUNT(*) AS approved_count,
       ROUND(SUM(amount), 2) AS total_amount,
       ROUND(SUM(amount), 2) AS approved_amount
FROM ferry_charges
WHERE status = 'approved'
GROUP BY strftime('%Y-%m', charged_at), card_country
ORDER BY month, card_country;
