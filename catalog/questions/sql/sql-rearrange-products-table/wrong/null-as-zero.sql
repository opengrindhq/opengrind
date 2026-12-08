SELECT loaf_name, 'Harbour' AS store_name, COALESCE(price_harbour, 0) AS price
FROM loaf_prices
UNION ALL
SELECT loaf_name, 'Hill', COALESCE(price_hill, 0)
FROM loaf_prices
UNION ALL
SELECT loaf_name, 'Mill', COALESCE(price_mill, 0)
FROM loaf_prices;
