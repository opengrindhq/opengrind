You are given a grid of 0s and 1s with some number of rows and columns. Choose a square block of cells that lies entirely inside the grid. The block counts as bordered when every cell on its outer ring is 1. The cells inside the ring may be anything. A block of one cell is a square too, so a single 1 is bordered.

Return the number of cells in the largest bordered square, or 0 if the grid holds no 1s.

## Constraints

- `1 <= grid.length <= 100`
- `1 <= grid[0].length <= 100`
- Every row has `grid[0].length` cells.
- `grid[i][j]` is 0 or 1.
