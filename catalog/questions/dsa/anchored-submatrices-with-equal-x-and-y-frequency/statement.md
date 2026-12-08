You are given a grid with `rows` rows and `cols` columns, indexed from 0. Each cell holds `X`, `Y` or `.`.

Count the submatrices that contain the top-left cell `grid[0][0]`. Every such submatrix starts at that corner and reaches some row and some column. A submatrix counts when it holds the same number of `X` cells as `Y` cells, and at least one `X` cell. Return that count.

## Constraints

- `1 <= rows, cols <= 1000`
- Each cell is `X`, `Y` or `.`.
