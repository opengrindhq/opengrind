SELECT ROW_NUMBER() OVER (ORDER BY rain_mm, sun_hours DESC, plot_id) AS slot,
       rain_mm AS smallest_rain_mm,
       sun_hours AS largest_sun_hours
FROM allotment_plots
ORDER BY slot;
