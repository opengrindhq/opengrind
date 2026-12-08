SELECT ROUND(COALESCE(SUM(h.value_2016), 0), 2) AS total_2016
FROM hive_stock h
WHERE EXISTS (
    SELECT 1 FROM hive_stock o
    WHERE o.value_2015 = h.value_2015 AND o.hive_id <> h.hive_id)
  AND NOT EXISTS (
    SELECT 1 FROM hive_stock o
    WHERE o.site_lat = h.site_lat AND o.site_lon = h.site_lon AND o.hive_id <> h.hive_id);
