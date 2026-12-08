## Check every pair

Look at each pair of positions `i < j` and count the ones whose values differ by `k`. With at most 200 values there are under 20,000 pairs, so this is fast enough at the limits. It is O(n²) time and O(1) space.

## Count each value and its partner

Two values can only pair when they are exactly `k` apart. So count how often each value appears. Then, for each value `v`, every copy of `v` pairs with every copy of `v + k`. That gives `count[v] × count[v + k]` pairs. Add those products up.

Each pair is counted once, from its smaller value, because `k` is at least 1 and `v` and `v + k` are never the same value.

Take `nums = [2, 4, 6, 8, 1, 3]` with `k = 2`. Every value appears once, so each product is 1 or 0:

| Value `v` | Count | Count of `v + 2` | Product |
|---|---|---|---|
| 1 | 1 | 1 (the 3) | 1 |
| 2 | 1 | 1 (the 4) | 1 |
| 3 | 1 | 0 | 0 |
| 4 | 1 | 1 (the 6) | 1 |
| 6 | 1 | 1 (the 8) | 1 |
| 8 | 1 | 0 | 0 |

The products add up to 4.

Building the counts takes one pass over the list, and each distinct value is checked once. That is O(n) time and O(n) space for the counts.
