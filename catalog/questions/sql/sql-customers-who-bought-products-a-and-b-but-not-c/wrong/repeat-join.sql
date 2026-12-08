SELECT s.customer_id
FROM till_receipts s
JOIN till_receipts b ON b.customer_id = s.customer_id AND b.item = 'brioche'
WHERE s.item = 'sourdough'
  AND NOT EXISTS (SELECT 1 FROM till_receipts c WHERE c.customer_id = s.customer_id AND c.item = 'croissant')
ORDER BY s.customer_id;
