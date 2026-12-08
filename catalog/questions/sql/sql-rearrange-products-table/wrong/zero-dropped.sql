SELECT loaf_name, 'Harbour' AS store_name, price_harbour AS price
FROM loaf_prices
WHERE price_harbour > 0
UNION ALL
SELECT loaf_name, 'Hill', price_hill
FROM loaf_prices
WHERE price_hill > 0
UNION ALL
SELECT loaf_name, 'Mill', price_mill
FROM loaf_prices
WHERE price_mill > 0;
