SELECT ROUND(COALESCE(SUM(h.value_2016), 0), 2) AS total_2016
FROM hive_stock h
WHERE h.value_2015 IN (
    SELECT value_2015 FROM hive_stock
    GROUP BY value_2015
    HAVING COUNT(*) = 2)
  AND NOT EXISTS (
    SELECT 1 FROM hive_stock o
    WHERE o.site_lat = h.site_lat AND o.site_lon = h.site_lon AND o.hive_id <> h.hive_id);
