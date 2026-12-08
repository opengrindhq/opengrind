CREATE TABLE pizza_toppings (
  topping_id   INTEGER PRIMARY KEY,
  topping_name TEXT NOT NULL UNIQUE,  -- one row per topping; a name is never repeated
  cost         REAL NOT NULL          -- price of this topping on one pizza, in pounds
);
