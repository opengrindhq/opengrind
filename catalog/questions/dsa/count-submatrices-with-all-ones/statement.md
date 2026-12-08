You get a grid `mat` with `m` rows and `n` columns. Every cell holds a 0 or a 1.

A submatrix is a rectangle of cells that covers consecutive rows and consecutive columns of the grid. It counts when every cell in it holds a 1. A single cell holding a 1 is a submatrix, and so is a long thin strip of 1s that lies in one row or one column.

Return how many submatrices contain only 1s. Two submatrices count as different when they cover different sets of cells.

## Constraints

- `1 <= m, n <= 150`
- `mat[i][j]` is 0 or 1.
