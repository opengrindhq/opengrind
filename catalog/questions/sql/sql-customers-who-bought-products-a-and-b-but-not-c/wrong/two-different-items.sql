SELECT customer_id
FROM till_receipts
GROUP BY customer_id
HAVING COUNT(DISTINCT item) = 2
ORDER BY customer_id;
