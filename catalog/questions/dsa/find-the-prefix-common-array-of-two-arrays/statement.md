You are given two lists, `a` and `b`. Each holds every whole number from 1 to n exactly once, in some order.

Build a list `c` of the same length. `c[i]` is the number of values that appear both among the first `i + 1` entries of `a` and among the first `i + 1` entries of `b`.

Return `c`.

## Constraints

- `1 <= a.length == b.length <= 50`
- `1 <= a[i], b[i] <= a.length`
- Each list holds every value from 1 to `a.length` exactly once.
