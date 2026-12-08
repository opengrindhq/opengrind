You are given a grid of integers with `m` rows and `n` columns. A path moves from one cell to the next, up, down, left or right, one cell at a time. Each cell on a path must hold a larger value than the cell before it.

A path cannot visit a cell twice. Moves cannot be diagonal, and the grid does not wrap around its edges.

Return the number of cells in the longest such path. A path that is a single cell has length 1.

## Constraints

- `m == matrix.length` and `n == matrix[i].length`
- `1 <= m, n <= 200`
- `0 <= matrix[i][j] <= 2^31 - 1`
