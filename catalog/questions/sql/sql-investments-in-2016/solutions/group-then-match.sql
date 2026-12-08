SELECT ROUND(COALESCE(SUM(h.value_2016), 0), 2) AS total_2016
FROM hive_stock h
WHERE h.value_2015 IN (
    SELECT value_2015 FROM hive_stock
    GROUP BY value_2015
    HAVING COUNT(*) > 1)
  AND EXISTS (
    SELECT 1 FROM (
      SELECT site_lat, site_lon FROM hive_stock
      GROUP BY site_lat, site_lon
      HAVING COUNT(*) = 1) s
    WHERE s.site_lat = h.site_lat AND s.site_lon = h.site_lon);
