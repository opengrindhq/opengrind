You are given a grid `mat` with `m` rows and `n` columns. Every cell holds a 0 or a 1.

A press picks one cell. It flips that cell and every cell that shares an edge with it: up, down, left and right. A flip turns a 1 into a 0, and a 0 into a 1. A neighbour that would be off the grid is skipped.

<figure data-figure="question"></figure>

Return the fewest presses that leave every cell at 0. If no presses can do that, return -1. A grid of all zeros needs 0 presses.

## Constraints

- `1 <= m <= 3` and `1 <= n <= 3`
- Every row of `mat` has `n` values.
- Each `mat[i][j]` is 0 or 1.
