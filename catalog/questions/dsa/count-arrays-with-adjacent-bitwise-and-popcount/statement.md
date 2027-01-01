You are given three integers `n`, `m` and `k`. Count the arrays of `n` values where each value is an integer from `0` to `2^m - 1`, so it fits in `m` bits. Values may repeat.

An array is good when every two neighbours `a` and `b` share exactly `k` set bits. That means the bitwise AND of `a` and `b` has exactly `k` bits equal to 1.

The picture below shows two arrays for `n = 3`, `m = 2`, `k = 1`.

<figure data-figure="question"></figure>

Return the number of good arrays, modulo 1000000007. An array of one value has no neighbours, so it is always good.

## Constraints
- `1 <= n <= 100000`
- `1 <= m <= 30`
- `0 <= k <= m`
