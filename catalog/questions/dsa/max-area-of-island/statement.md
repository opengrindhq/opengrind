You are given a grid of 0s and 1s. A 1 is land and a 0 is water. An island is a group of land cells joined up, down, left or right; cells that touch only at a corner are not joined. Cells outside the grid count as water.

Return the area of the largest island, which is the number of land cells in it. If the grid has no land, return 0.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` is the number of columns.
- Every row has the same length.
- Each `grid[i][j]` is 0 or 1.
