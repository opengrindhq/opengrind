A beekeeping co-op values each of its hives once a year. Each row of `hive_stock` is one hive, and `hive_id` is unique.

`site_lat` and `site_lon` say where the hive stands. `value_2015` and `value_2016` are its values in pounds for those two years. `keeper` is the person who looks after it, and one keeper can have several hives. No column is ever NULL.

A hive counts when it passes both tests:

- At least one other hive has the same `value_2015`. It does not matter whether that other hive counts.
- No other hive stands on the same site. Two hives are on the same site only when both `site_lat` and `site_lon` are equal.

Add up `value_2016` for the hives that count, rounded to two decimals. If no hive counts, the total is 0.

## Output

One row with one column, `total_2016`.
