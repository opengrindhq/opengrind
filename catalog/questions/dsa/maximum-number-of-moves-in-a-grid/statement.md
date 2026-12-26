You are given a grid of positive whole numbers, `grid`, with `m` rows and `n` columns.

You may start in any cell of the first column. From a cell in row `r` and column `c`, you may step to one of three cells in column `c + 1`: row `r - 1`, row `r` or row `r + 1`. A cell outside the grid doesn't count. A step is allowed only when the value you step to is strictly bigger than the value you leave.

Return the largest number of steps you can make. If no cell of the first column has an allowed step, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^6`
