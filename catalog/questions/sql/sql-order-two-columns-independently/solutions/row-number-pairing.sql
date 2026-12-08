WITH rain AS (
  SELECT rain_mm AS v,
         ROW_NUMBER() OVER (ORDER BY rain_mm, plot_id) AS slot
  FROM allotment_plots
),
sun AS (
  SELECT sun_hours AS v,
         ROW_NUMBER() OVER (ORDER BY sun_hours DESC, plot_id) AS slot
  FROM allotment_plots
)
SELECT rain.slot AS slot,
       rain.v AS smallest_rain_mm,
       sun.v AS largest_sun_hours
FROM rain
JOIN sun ON sun.slot = rain.slot
ORDER BY rain.slot;
