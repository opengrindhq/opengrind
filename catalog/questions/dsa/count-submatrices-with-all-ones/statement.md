You get a grid `mat` with `m` rows and `n` columns. Every cell holds a 0 or a 1.

A submatrix is a rectangle of cells: some consecutive rows, crossed with some consecutive columns. Count the submatrices in which every cell holds a 1, and return that count.

<figure data-figure="question"></figure>

Any size counts, from a single 1 to the whole grid. Two submatrices are different when they cover different cells, even if they have the same shape or overlap. If the grid has no 1, return 0.

## Constraints

- `1 <= m, n <= 150`
- `mat[i][j]` is 0 or 1.
