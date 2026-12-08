SELECT item_id, sold_year AS first_year, units AS quantity, unit_price AS price
FROM bakery_sales
WHERE sold_year = (SELECT MIN(sold_year) FROM bakery_sales);
