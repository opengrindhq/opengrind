SELECT DISTINCT customer_id
FROM till_receipts
WHERE customer_id IN (SELECT customer_id FROM till_receipts WHERE item = 'sourdough')
  AND customer_id IN (SELECT customer_id FROM till_receipts WHERE item = 'brioche')
ORDER BY customer_id;
