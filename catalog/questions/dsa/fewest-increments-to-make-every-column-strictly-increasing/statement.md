You are given a grid of integers, none below zero, with `m` rows and `n` columns. In one operation, you add 1 to any single cell.

Make every column strictly increasing from top to bottom: each cell must be bigger than the cell directly above it. Equal is not enough. Rows have no rule of their own.

<figure data-figure="question"></figure>

Return the fewest operations needed. If every column already follows the rule, return 0.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 50`
- `0 <= grid[i][j] < 2500`
