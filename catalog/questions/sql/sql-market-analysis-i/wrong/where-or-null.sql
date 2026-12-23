SELECT c.customer_id, c.joined_on, COUNT(o.order_id) AS orders_in_2019
FROM customers AS c
LEFT JOIN orders AS o
  ON o.customer_id = c.customer_id
WHERE (o.ordered_on >= '2019-01-01' AND o.ordered_on <= '2019-12-31')
   OR o.order_id IS NULL
GROUP BY c.customer_id, c.joined_on
ORDER BY c.customer_id;
