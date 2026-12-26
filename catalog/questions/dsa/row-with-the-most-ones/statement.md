You are given a grid `mat` whose cells are all 0 or 1. In every row, the zeros come first and then the ones. A row can also be all zeros or all ones.

Return the index of the row with the most ones. Rows are counted from 0.

- If several rows tie for the most ones, return the smallest of their indices.
- If the grid has no 1 at all, return -1.

The picture shows the grid of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= mat.length <= 100`
- `1 <= mat[0].length <= 100`
- Every row has the same length.
- `mat[i][j]` is 0 or 1.
- Every row is sorted in ascending order.
