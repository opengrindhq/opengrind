You are given a matrix `grid` of costs with `n` rows and `m` columns. Row 0 is the top row and column 0 is the left column.

You start at the bottom-left cell, row `n - 1`, column 0. You must reach the bottom-right cell, row `n - 1`, column `m - 1`. Each move goes one column to the right, in one of three ways: up and to the right, straight right, or down and to the right. You can't leave the matrix.

The cost of a path is the sum of the costs of every cell it visits, including the start and the end cells.

Return the minimum cost of any path from the start to the end.

## Constraints

- `1 <= n, m <= 100`
- `0 <= grid[i][j] <= 100`
