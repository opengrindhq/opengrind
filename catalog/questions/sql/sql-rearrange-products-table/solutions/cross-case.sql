SELECT loaf_name, store_name, price
FROM (
  SELECT l.loaf_name AS loaf_name,
         s.store_name AS store_name,
         CASE s.store_name
           WHEN 'Harbour' THEN l.price_harbour
           WHEN 'Hill' THEN l.price_hill
           ELSE l.price_mill
         END AS price
  FROM loaf_prices AS l
  CROSS JOIN (SELECT 'Harbour' AS store_name UNION ALL SELECT 'Hill' UNION ALL SELECT 'Mill') AS s
)
WHERE price IS NOT NULL;
