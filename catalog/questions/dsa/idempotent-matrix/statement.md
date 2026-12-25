You are given a square matrix `matrix` with `N` rows and `N` columns. A matrix is **idempotent** when multiplying it by itself gives back the same matrix.

The entry in row `i` and column `j` of the product comes from row `i` and column `j` of `matrix`. Multiply the first number of that row by the first number of that column, the second by the second, and so on. The entry is the sum of those results.

Return `true` if every entry of the product equals the entry of `matrix` in the same place, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 1000`, where `N` is the number of rows
- Every row has `N` entries
- `-100 <= matrix[i][j] <= 100`, and every entry is an integer
