You are given a grid `mat` with `m` rows and `n` columns. Every cell holds a 0 or a 1.

One press chooses a single cell. The press flips that cell and every cell that shares an edge with it. A flip turns a 1 into a 0 and a 0 into a 1. Neighbours that fall off the edge of the grid are simply skipped.

Return the fewest presses that leave every cell at 0. If no sequence of presses can do that, return -1. A grid that is already all zeros needs 0 presses.

## Constraints

- `1 <= m <= 3` and `1 <= n <= 3`
- Every row of `mat` has `n` values.
- Each `mat[i][j]` is 0 or 1.
