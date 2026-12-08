SELECT item_id, MIN(sold_year) AS first_year, units AS quantity, unit_price AS price
FROM bakery_sales
GROUP BY item_id;
