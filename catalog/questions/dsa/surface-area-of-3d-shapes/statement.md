You are given a square grid `grid` with `n` rows and `n` columns. Each value `grid[i][j]` is the height of a tower: that many unit cubes stacked on cell `(i, j)`. A height of 0 means the cell is empty.

Cubes that touch are glued together, so a face shared by two neighbouring cubes is hidden inside the shape and does not count. Every face that is still exposed counts, including the bottom face of each shape.

Return the total surface area of all the cubes.

## Constraints

- `grid` is square: it has `n` rows, and each row has `n` values.
- `1 <= n <= 50`
- `0 <= grid[i][j] <= 50`
