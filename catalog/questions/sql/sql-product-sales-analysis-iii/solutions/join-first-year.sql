WITH first_years AS (
  SELECT item_id, MIN(sold_year) AS first_year
  FROM bakery_sales
  GROUP BY item_id
)
SELECT s.item_id AS item_id,
       f.first_year AS first_year,
       s.units AS quantity,
       s.unit_price AS price
FROM bakery_sales AS s
JOIN first_years AS f
  ON f.item_id = s.item_id AND s.sold_year = f.first_year;
