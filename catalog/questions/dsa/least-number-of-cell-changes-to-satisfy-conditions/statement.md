You get a grid of digits with `m` rows and `n` columns. One operation overwrites one cell with any non-negative integer.

<figure data-figure="question"></figure>

Change cells until both of these hold for every cell:

- It equals the cell directly below it, if there is one.
- It differs from the cell directly to its right, if there is one.

Return the fewest operations needed. If the grid already follows both rules, return `0`.

## Constraints

- `1 <= m, n <= 1000`
- `0 <= grid[i][j] <= 9`
