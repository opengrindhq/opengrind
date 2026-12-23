WITH own_site AS (
    SELECT * FROM hive_stock h
    WHERE NOT EXISTS (
      SELECT 1 FROM hive_stock o
      WHERE o.site_lat = h.site_lat AND o.site_lon = h.site_lon AND o.hive_id <> h.hive_id))
SELECT ROUND(COALESCE(SUM(s.value_2016), 0), 2) AS total_2016
FROM own_site s
WHERE EXISTS (
    SELECT 1 FROM own_site t
    WHERE t.value_2015 = s.value_2015 AND t.hive_id <> s.hive_id);
