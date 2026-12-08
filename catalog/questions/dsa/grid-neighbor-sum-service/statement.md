Implement a class named `NeighborSum`. Its constructor takes `grid`, a square grid with `n` rows and `n` columns. Its two methods answer questions about a value in that grid:

- `adjacent_sum(value)` returns the sum of the values directly above, below, left of, and right of `value`.
- `diagonal_sum(value)` returns the sum of the values that touch `value` at a corner.

Only neighbors that lie inside the grid count. Every value passed to either method appears in the grid.

## Constraints

- `3 <= n <= 10`
- The values in the grid are distinct, and each one is between `0` and `n * n - 1`.
- Every value passed to a method appears in the grid.
- The two methods are called at most `2 * n * n` times in total.
