You are given `grid`, a square grid of integers with `n` rows and `n` columns.

A block is a square of 3 neighbouring rows and 3 neighbouring columns, so it holds nine numbers. Blocks can overlap.

Build a new grid with `n - 2` rows and `n - 2` columns. The number at row `r`, column `c` is the largest number in the block whose top left corner is at row `r`, column `c` of `grid`. That block covers rows `r` to `r + 2` and columns `c` to `c + 2`.

<figure data-figure="question"></figure>

Return the new grid.

## Constraints

- `n == grid.length == grid[i].length`
- `3 <= n <= 100`
- `1 <= grid[i][j] <= 100`
