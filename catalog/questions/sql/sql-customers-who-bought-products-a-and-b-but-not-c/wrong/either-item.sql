SELECT DISTINCT customer_id
FROM till_receipts
WHERE item IN ('sourdough', 'brioche')
  AND customer_id NOT IN (SELECT customer_id FROM till_receipts WHERE item = 'croissant')
ORDER BY customer_id;
