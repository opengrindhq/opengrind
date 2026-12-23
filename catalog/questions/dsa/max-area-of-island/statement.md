You are given a grid of 0s and 1s, where 1 is land and 0 is water. An island is a group of land cells joined up, down, left or right. Cells that touch only at a corner are not joined.

Return the area of the largest island: the number of cells in it. If there is no land, return 0.

The picture shows the last example. Its islands have 2, 4 and 1 cells, so the answer is 4.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` is the number of columns.
- Every row has the same length.
- Each `grid[i][j]` is 0 or 1.
