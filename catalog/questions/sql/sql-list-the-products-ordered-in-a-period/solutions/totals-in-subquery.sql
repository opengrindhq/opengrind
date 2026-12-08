SELECT t.product_name AS product_name,
       t.total_units AS total_units
FROM (
  SELECT p.product_id, p.product_name, SUM(s.units) AS total_units
  FROM nursery_products p
  JOIN nursery_sales s ON s.product_id = p.product_id
  WHERE s.sold_at >= '2020-02-01'
    AND s.sold_at < '2020-03-01'
  GROUP BY p.product_id, p.product_name
) t
WHERE t.total_units >= 100;
