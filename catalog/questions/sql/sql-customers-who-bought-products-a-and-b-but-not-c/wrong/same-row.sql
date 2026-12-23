SELECT DISTINCT customer_id
FROM till_receipts
WHERE item = 'sourdough'
  AND item = 'brioche'
  AND item <> 'croissant'
ORDER BY customer_id;
