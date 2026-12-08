SELECT v.seller_id AS seller_id,
       CASE WHEN (
         SELECT i.brand
         FROM sales s
         JOIN items i ON i.item_id = s.item_id
         WHERE s.seller_id = v.seller_id
         ORDER BY s.sold_on, s.sale_id
         LIMIT 1 OFFSET 1
       ) = v.favorite_brand THEN 'yes' ELSE 'no' END AS answer
FROM sellers v
ORDER BY v.seller_id;
