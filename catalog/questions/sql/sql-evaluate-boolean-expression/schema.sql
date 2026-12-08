CREATE TABLE stations (
  station_name TEXT PRIMARY KEY,     -- name of the station, unique
  bikes        INTEGER NOT NULL    -- bikes held now; may be zero or negative
);

CREATE TABLE checks (
  check_id      INTEGER PRIMARY KEY,
  left_station  TEXT NOT NULL,      -- a station_name
  op            TEXT NOT NULL,      -- one of '>', '<', '='
  right_station TEXT NOT NULL       -- a station_name
);
