SELECT pairs.sold_on AS sold_on,
       COUNT(*) AS product_count,
       group_concat(pairs.product, ', ' ORDER BY pairs.product) AS products
FROM (SELECT DISTINCT sold_on, product FROM stall_sales) AS pairs
GROUP BY pairs.sold_on
ORDER BY pairs.sold_on;
