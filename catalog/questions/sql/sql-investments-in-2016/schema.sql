CREATE TABLE hive_stock (
  hive_id    INTEGER PRIMARY KEY,
  keeper     TEXT NOT NULL,
  site_lat   REAL NOT NULL,   -- latitude of the apiary the hive stands at
  site_lon   REAL NOT NULL,   -- longitude of the same apiary
  value_2015 REAL NOT NULL,   -- stock value in pounds, 2015
  value_2016 REAL NOT NULL    -- stock value in pounds, 2016
);
