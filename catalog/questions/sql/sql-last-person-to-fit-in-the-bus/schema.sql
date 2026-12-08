CREATE TABLE bus_queue (
  queue_no    INTEGER PRIMARY KEY,  -- boarding order; the lowest number boards first
  rider_name  TEXT NOT NULL,
  weight_kg   INTEGER NOT NULL      -- whole kilograms, always above zero
);
