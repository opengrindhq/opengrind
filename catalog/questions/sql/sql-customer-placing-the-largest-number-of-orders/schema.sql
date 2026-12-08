CREATE TABLE bakery_pickups (
  pickup_id INTEGER PRIMARY KEY,
  buyer     TEXT NOT NULL,   -- name of the person who collected the order
  picked_on TEXT NOT NULL    -- day collected, 'YYYY-MM-DD'; many pickups can share a day
);
