You are given a grid `matrix` of integers with `m` rows and `n` columns. Two rules hold:

- Each row is sorted from smallest to largest, left to right.
- Each column is sorted from smallest to largest, top to bottom.

Values may repeat, in a row, in a column or elsewhere in the grid. A row can start below the value the row above it ends on.

Given an integer `target`, return `true` if it is anywhere in the grid, and `false` if it isn't.

<figure data-figure="question"></figure>

## Constraints

- `m == matrix.length` and `n == matrix[i].length`
- `1 <= m, n <= 300`
- `-10^9 <= matrix[i][j], target <= 10^9`
