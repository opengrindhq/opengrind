CREATE TABLE allotment_plots (
  plot_id   INTEGER PRIMARY KEY,
  rain_mm   INTEGER NOT NULL,   -- rain received over the season, whole millimetres
  sun_hours INTEGER NOT NULL    -- sunshine received over the season, whole hours
);
