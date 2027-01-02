Write a class named `NeighborSum`. Its constructor takes `grid`, a square grid of numbers with `n` rows and `n` columns. It has two methods:

- `adjacent_sum(value)` returns the sum of the cells directly above, below, left and right of `value`.
- `diagonal_sum(value)` returns the sum of the cells that touch `value` at a corner.

Only cells inside the grid count. The sum never includes `value` itself.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10`
- Every number from `0` to `n * n - 1` appears in the grid exactly once.
- Every `value` passed to a method is in the grid. The same value may be asked about more than once.
- The two methods are called at most `2 * n * n` times in total.
