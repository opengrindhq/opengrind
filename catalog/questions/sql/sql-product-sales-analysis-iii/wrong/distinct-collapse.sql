SELECT DISTINCT s.item_id AS item_id,
       s.sold_year AS first_year,
       s.units AS quantity,
       s.unit_price AS price
FROM bakery_sales AS s
WHERE s.sold_year = (
  SELECT MIN(t.sold_year)
  FROM bakery_sales AS t
  WHERE t.item_id = s.item_id
);
