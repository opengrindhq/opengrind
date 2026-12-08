You get one array `x` of `N` integers, where `N` is the length of the array. You may rearrange its values in any order.

For an arrangement `a`, its value is the sum over every position `i` from 0 to `N - 1` of `(a[i] - i)^2`.

Return the largest value that any rearrangement can reach.

## Constraints

- `1 <= N <= 10^4`
- `1 <= x[i] <= 10^5`
- The answer can be about `10^14`, so use a 64-bit integer.
