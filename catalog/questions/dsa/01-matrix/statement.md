You are given a grid of 0s and 1s. For each cell, find how many steps it takes to reach the nearest 0. A step moves one cell up, down, left or right, never diagonally, and may pass through any cell. A cell that is itself 0 needs 0 steps.

<figure data-figure="question"></figure>

Return a new grid of the same size, holding that number for each cell.

## Constraints

- `1 <= m, n <= 10^4`, where `m` is the number of rows and `n` is the number of columns.
- `1 <= m * n <= 10^4`
- Every row has the same length.
- Each `mat[i][j]` is 0 or 1.
- The grid has at least one 0.
