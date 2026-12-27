Read an array from left to right and keep a running best, which starts at 0. When a value is larger than the best, it becomes the new best. That is one raise. A value that ties the best or is smaller changes nothing.

You are given three integers `n`, `m` and `k`. Count the arrays that have:

- exactly `n` values,
- every value an integer from 1 to `m`,
- exactly `k` raises.

Values may repeat. Return the count modulo 10^9 + 7. If no array fits, return 0.

The picture shows every array for `n = 2`, `m = 2` and `k = 1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 50`
- `1 <= m <= 100`
- `0 <= k <= 50`
