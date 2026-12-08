You are given a grid `matrix` of integers with `m` rows and `n` columns. Two rules hold:

- Each row is in non-decreasing order (a value may repeat inside a row).
- The first value of every row is larger than the last value of the row above it.

Given an integer `target`, return `true` if `target` appears anywhere in the grid, and `false` otherwise.

Your solution must run in O(log(m * n)) time.

## Constraints

- `m == matrix.length` and `n == matrix[i].length`
- `1 <= m, n <= 100`
- `-10^4 <= matrix[i][j], target <= 10^4`
