SELECT c.customer_id,
       c.joined_on,
       (SELECT COUNT(*)
        FROM orders AS o
        WHERE o.customer_id = c.customer_id
          AND o.ordered_on BETWEEN '2019-01-01' AND '2019-12-31') AS orders_in_2019
FROM customers AS c
ORDER BY c.customer_id;
