SELECT strftime('%Y-%m', charged_at) AS month,
       card_country,
       COUNT(*) AS transactions,
       COUNT(CASE WHEN status = 'approved' THEN 1 END) AS approved_count,
       ROUND(SUM(amount), 2) AS total_amount,
       ROUND(COALESCE(SUM(CASE WHEN status = 'approved' THEN amount END), 0), 2) AS approved_amount
FROM ferry_charges
WHERE card_country IS NOT NULL
GROUP BY strftime('%Y-%m', charged_at), card_country
ORDER BY month, card_country;
