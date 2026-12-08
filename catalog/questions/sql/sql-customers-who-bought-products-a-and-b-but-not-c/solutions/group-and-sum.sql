SELECT customer_id
FROM till_receipts
GROUP BY customer_id
HAVING SUM(item = 'sourdough') > 0
   AND SUM(item = 'brioche') > 0
   AND SUM(item = 'croissant') = 0
ORDER BY customer_id;
