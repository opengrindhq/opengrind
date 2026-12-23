SELECT DISTINCT t.customer_id
FROM till_receipts t
WHERE t.item = 'sourdough'
  AND EXISTS (SELECT 1 FROM till_receipts b WHERE b.customer_id = t.customer_id AND b.item = 'brioche')
  AND t.item <> 'croissant'
ORDER BY t.customer_id;
