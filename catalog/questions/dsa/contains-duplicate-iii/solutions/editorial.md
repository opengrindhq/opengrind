## Check the recent window

For each position, look back at the values up to `index_diff` positions before it. If any of them is within `value_diff` of the current value, the answer is `true`. This is correct, and it is easy to get right. But a long list with a wide window means many comparisons: about n × index_diff in all, which is far too many for 100,000 values.

## Buckets of recent values

Cut the number line into buckets of width `value_diff + 1`, and put each value into the bucket that holds it. Two values in one bucket differ by at most `value_diff`, so a bucket never needs more than one value. A close partner for a new value can only sit in its own bucket or in one of the two neighbouring buckets.

Keep a table from bucket number to the value in it, for the last `index_diff` positions only. When a value falls out of that window, remove its bucket. For each new value, look at three buckets at most. Use floor division, so that -1 and 1 land in different buckets.

Take `nums = [8, 2, 14, 5]`, `index_diff = 2` and `value_diff = 3`. The buckets have width 4.

| Position | Value | Bucket | Check | Table after |
|---|---|---|---|---|
| 0 | 8 | 2 | nothing to check | {2: 8} |
| 1 | 2 | 0 | nothing to check | {2: 8, 0: 2} |
| 2 | 14 | 3 | bucket 2 holds 8, and 14 - 8 = 6 is too far | {0: 2, 3: 14} after removing position 0 |
| 3 | 5 | 1 | bucket 0 holds 2, and 5 - 2 = 3 is close enough | answer true |

Each value is inserted and removed once, and each check looks at three buckets. The expected time is O(n), and the table never holds more than `index_diff` values, so the space is O(min(n, index_diff)).
