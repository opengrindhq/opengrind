SELECT loaf_name, 'Harbour' AS store_name, price_harbour AS price
FROM loaf_prices
WHERE price_harbour IS NOT NULL
UNION ALL
SELECT loaf_name, 'Hill', price_hill
FROM loaf_prices
WHERE price_hill IS NOT NULL
UNION ALL
SELECT loaf_name, 'Mill', price_mill
FROM loaf_prices
WHERE price_mill IS NOT NULL;
