WITH a AS (
  SELECT v, ROW_NUMBER() OVER (ORDER BY v) AS slot
  FROM (SELECT DISTINCT rain_mm AS v FROM allotment_plots)
),
b AS (
  SELECT v, ROW_NUMBER() OVER (ORDER BY v DESC) AS slot
  FROM (SELECT DISTINCT sun_hours AS v FROM allotment_plots)
)
SELECT a.slot AS slot, a.v AS smallest_rain_mm, b.v AS largest_sun_hours
FROM a
JOIN b ON b.slot = a.slot
ORDER BY a.slot;
