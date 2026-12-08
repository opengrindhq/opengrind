SELECT p.product_name AS product_name,
       SUM(s.units) AS total_units
FROM nursery_products p
JOIN nursery_sales s ON s.product_id = p.product_id
GROUP BY p.product_id, p.product_name
HAVING SUM(s.units) >= 100;
