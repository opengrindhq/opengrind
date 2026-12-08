CREATE TABLE rider_profiles (
  rider_id     INTEGER PRIMARY KEY,   -- one row per rider
  display_name TEXT NOT NULL
);

CREATE TABLE rider_balances (
  rider_id      INTEGER PRIMARY KEY,  -- at most one row per rider
  balance_pence INTEGER               -- NULL means the balance is not recorded yet; the row still exists
);
