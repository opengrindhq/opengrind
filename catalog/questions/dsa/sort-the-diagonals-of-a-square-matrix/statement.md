You are given a square grid `grid` with `n` rows and `n` columns. Rows and columns are numbered from 0.

A diagonal is a run of cells that each step one row down and one column right. Every cell belongs to exactly one diagonal.

Sort the values along each diagonal as follows:

- On the main diagonal (from the top-left cell to the bottom-right cell) and on every diagonal below it, the values must not increase as you go down and to the right.
- On every diagonal above the main diagonal, the values must not decrease as you go down and to the right.

Return the resulting grid.

## Constraints

- `grid.length == grid[i].length == n`
- `1 <= n <= 10`
- `-10^5 <= grid[i][j] <= 10^5`
