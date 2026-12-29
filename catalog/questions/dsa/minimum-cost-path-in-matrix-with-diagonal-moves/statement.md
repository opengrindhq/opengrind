You are given a matrix `grid` of costs with `n` rows and `m` columns. Row 0 is the top row and column 0 is the left column.

You start at the bottom-left cell, row `n - 1`, column 0. You must end at the bottom-right cell, row `n - 1`, column `m - 1`.

Each move goes one column to the right. The row goes up by one, stays the same, or goes down by one. You can't leave the matrix.

<figure data-figure="question"></figure>

The cost of a path is the sum of all the cells it visits, including the start and the end.

Return the cost of the cheapest path. There is always one, because you can move straight along the bottom row. If the matrix has one column, the start is also the end.

## Constraints

- `1 <= n, m <= 100`
- `0 <= grid[i][j] <= 100`
