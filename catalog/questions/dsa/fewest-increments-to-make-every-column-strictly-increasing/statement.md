You are given a grid of non-negative integers with `m` rows and `n` columns. In one operation you add 1 to any single cell.

Make every column strictly increasing when read from the top row to the bottom row. In each column, every cell must be bigger than the cell directly above it.

Return the fewest operations needed.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 50`
- `0 <= grid[i][j] < 2500`
