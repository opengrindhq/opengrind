SELECT region_label
FROM atlas_regions
WHERE land_km2 >= 500000
UNION ALL
SELECT region_label
FROM atlas_regions
WHERE headcount >= 40000000
ORDER BY region_label;
