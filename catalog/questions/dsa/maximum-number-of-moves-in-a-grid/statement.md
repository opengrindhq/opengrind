You are given a grid of positive whole numbers, `grid`, with `m` rows and `n` columns.

You may start in any cell of the first column. From a cell in row `r` and column `c`, you may step to one of the three cells in column `c + 1`: row `r - 1`, row `r`, or row `r + 1`. Only rows that exist in the grid count. A step is allowed only when the value in the cell you step to is strictly bigger than the value in the cell you leave.

Return the largest number of steps you can make, starting from any cell in the first column. If no starting cell has an allowed step, the answer is 0.

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^6`
