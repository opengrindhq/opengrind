A beekeeping co-op values the stock of each hive every year. Each row of `hive_stock` is one hive. A `keeper` looks after the hive at an apiary, and the apiary is at `site_lat` and `site_lon`. `value_2015` and `value_2016` are the stock values in pounds for those two years. No column is ever NULL. Keeper names can repeat, and several hives can stand at the same apiary.

A hive counts when both of these hold:

- Its `value_2015` is equal to the `value_2015` of at least one other hive.
- No other hive has the same `site_lat` and the same `site_lon` as it. A match on only one of the two coordinates does not make two sites the same.

Return one row with one column, `total_2016`: the sum of `value_2016` over the hives that count, rounded to two decimals. If no hive counts, `total_2016` is 0.

## Output

One column, `total_2016`, with exactly one row. The row order is in any order.
