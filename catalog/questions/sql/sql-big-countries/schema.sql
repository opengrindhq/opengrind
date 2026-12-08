CREATE TABLE atlas_regions (
  region_label TEXT PRIMARY KEY,   -- name of the country, unique
  land_km2     INTEGER NOT NULL,   -- land area in square kilometres
  headcount    INTEGER NOT NULL    -- population in people
);
