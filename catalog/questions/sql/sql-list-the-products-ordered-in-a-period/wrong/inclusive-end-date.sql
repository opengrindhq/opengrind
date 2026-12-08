SELECT p.product_name AS product_name,
       SUM(s.units) AS total_units
FROM nursery_products p
JOIN nursery_sales s ON s.product_id = p.product_id
WHERE s.sold_at BETWEEN '2020-02-01' AND '2020-02-29'
GROUP BY p.product_id, p.product_name
HAVING SUM(s.units) >= 100;
