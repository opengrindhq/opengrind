Count the arrays of `n` values where each value is a whole number from `0` to `2^m - 1`. Write `popcount(x)` for the number of 1 bits in `x`.

An array is good when every two neighbours `a` and `b` satisfy `popcount(a AND b) = k`, where AND is the bitwise AND.

Return the number of good arrays, modulo 1000000007.

## Constraints
- `1 <= n <= 100000`
- `1 <= m <= 30`
- `0 <= k <= m`
