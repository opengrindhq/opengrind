You get a grid of digits with `m` rows and `n` columns. Each operation overwrites one cell with any non-negative integer.

Change cells until both of these hold for every cell:

- A cell equals the cell directly below it, when there is one.
- A cell differs from the cell directly to its right, when there is one.

Return the fewest operations needed.

## Constraints

- `1 <= m, n <= 1000`
- `0 <= grid[i][j] <= 9`
