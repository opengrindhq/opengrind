CREATE TABLE day_rate_sales (
  sale_id      INTEGER PRIMARY KEY,
  product_name TEXT NOT NULL,   -- product sold at a daily price
  from_day     TEXT NOT NULL,   -- first day the price applies, 'YYYY-MM-DD', included
  to_day       TEXT NOT NULL,   -- last day the price applies, 'YYYY-MM-DD', included; never before from_day
  daily_price  REAL NOT NULL    -- pounds per day
);
