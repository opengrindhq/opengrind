You are given a grid of integers, `matrix`, and an integer `target`.

A submatrix is an unbroken rectangle of cells. It can be a single cell, part of a row, or the whole grid. Its sum is the total of its cells.

Return how many submatrices have a sum equal to `target`. Two submatrices are different when they cover different cells, even if they hold the same values. If none has that sum, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matrix.length <= 100`
- `1 <= matrix[0].length <= 100`, and every row has the same length
- `-1000 <= matrix[i][j] <= 1000`
- `-10^8 <= target <= 10^8`
