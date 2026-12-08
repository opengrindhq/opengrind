WITH ranked AS (
  SELECT s.seller_id,
         i.brand,
         ROW_NUMBER() OVER (PARTITION BY s.seller_id ORDER BY s.sold_on, s.sale_id) AS rn
  FROM sales s
  JOIN items i ON i.item_id = s.item_id
),
second_sale AS (
  SELECT seller_id, brand FROM ranked WHERE rn = 2
)
SELECT v.seller_id AS seller_id,
       CASE WHEN sc.brand IS NOT NULL AND sc.brand = v.favorite_brand THEN 'yes' ELSE 'no' END AS answer
FROM sellers v
LEFT JOIN second_sale sc ON sc.seller_id = v.seller_id
ORDER BY v.seller_id;
