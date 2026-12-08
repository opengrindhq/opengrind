Two arrays of integers, `a` and `b`, each have `n` elements.

A split at `k` cuts `a` into the part from index 0 through `k` and the part from index `k + 1` through the end. It cuts `b` the same way. The split is fair when all four parts have the same sum: the left part of `a`, the right part of `a`, the left part of `b` and the right part of `b`.

Both parts of each array must be non-empty, so `k` runs from 0 to `n - 2`.

Return the number of fair splits.

## Constraints

- `2 <= n <= 10^5`
- `-10^4 <= a[i], b[i] <= 10^4`
