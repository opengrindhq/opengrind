You get a grid of `0`s and `1`s. A square block is a square area of cells in which every cell is `1`. A single `1` is a square block of side 1. Four `1`s that form a 2 by 2 area make a square block of side 2, and so on.

Count every square block of `1`s in the grid, across all sizes, and return the total.

## Constraints

- `1 <= matrix.length <= 300`
- `1 <= matrix[0].length <= 300`
- every row of `matrix` has the same length
- `matrix[i][j]` is `0` or `1`
