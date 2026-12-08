A grid of whole numbers has `n` rows and `m` columns. For each cell, look at every other cell in the grid, multiply their values together, and take the result modulo 12345. That remainder is the answer for the cell. The cell's own value is left out of its product.

Return a new grid of the same size that holds the answer for every cell.

## Constraints

- `1 <= n <= 10^5`
- `1 <= m <= 10^5`
- `2 <= n * m <= 10^5`
- `1 <= grid[i][j] <= 10^9`
