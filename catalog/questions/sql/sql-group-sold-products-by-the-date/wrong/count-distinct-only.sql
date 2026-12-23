SELECT sold_on,
       COUNT(DISTINCT product) AS product_count,
       group_concat(product, ', ' ORDER BY product) AS products
FROM stall_sales
GROUP BY sold_on
ORDER BY sold_on;
