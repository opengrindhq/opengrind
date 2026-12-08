WITH a AS (
  SELECT rain_mm AS v, RANK() OVER (ORDER BY rain_mm) AS slot FROM allotment_plots
),
b AS (
  SELECT sun_hours AS v, RANK() OVER (ORDER BY sun_hours DESC) AS slot FROM allotment_plots
)
SELECT a.slot AS slot, a.v AS smallest_rain_mm, b.v AS largest_sun_hours
FROM a
JOIN b ON b.slot = a.slot
ORDER BY a.slot;
