You are given a grid of integers, `matrix`, and an integer `target`.

A submatrix is an unbroken block of cells. Choose a top row, a bottom row, a left column and a right column. The sum of the submatrix is the total of its cells.

Return how many non-empty submatrices have a sum equal to `target`. Two submatrices are different when they cover different cells.

## Constraints

- `1 <= matrix.length <= 100`
- `1 <= matrix[0].length <= 100`
- `-1000 <= matrix[i][j] <= 1000`
- `-10^8 <= target <= 10^8`
