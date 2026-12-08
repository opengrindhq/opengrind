WITH ranked AS (
  SELECT s.seller_id,
         i.brand,
         ROW_NUMBER() OVER (PARTITION BY s.seller_id ORDER BY s.sold_on, s.sale_id) AS rn
  FROM sales s
  JOIN items i ON i.item_id = s.item_id
)
SELECT v.seller_id AS seller_id,
       CASE WHEN r.brand IS NULL OR r.brand = v.favorite_brand THEN 'yes' ELSE 'no' END AS answer
FROM sellers v
LEFT JOIN ranked r ON r.seller_id = v.seller_id AND r.rn = 2
ORDER BY v.seller_id;
