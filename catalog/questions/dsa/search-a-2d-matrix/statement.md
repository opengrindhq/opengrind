You are given a grid `matrix` of integers with `m` rows and `n` columns. Two rules hold:

- Each row is sorted from smallest to largest, and a value may repeat inside a row.
- The first value of every row after the first is larger than the last value of the row above it.

Given an integer `target`, return `true` if it is anywhere in the grid, and `false` if it isn't.

<figure data-figure="question"></figure>

Your solution must run in O(log(m * n)) time.

## Constraints

- `m == matrix.length` and `n == matrix[i].length`
- `1 <= m, n <= 100`
- `-10^4 <= matrix[i][j], target <= 10^4`
