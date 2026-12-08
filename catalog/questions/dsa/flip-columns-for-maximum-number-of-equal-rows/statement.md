You are given a grid `matrix` of 0s and 1s with `m` rows and `n` columns. You may choose any set of columns and flip every cell in each chosen column, turning 0 into 1 and 1 into 0. The same flips apply to every row.

A row counts once every value in it is the same after the flips, so the row is all 0s or all 1s.

Return the largest number of rows that can count at the same time.

## Constraints

- `1 <= m, n <= 300`
- `matrix[i][j]` is either `0` or `1`.
