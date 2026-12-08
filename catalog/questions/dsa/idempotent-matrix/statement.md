You are given a square matrix `matrix` with `N` rows and `N` columns. Multiply the matrix by itself with the usual matrix product: entry (i, j) of the result is the sum, over every k, of `matrix[i][k]` times `matrix[k][j]`.

A matrix is idempotent when this product equals the matrix itself. Return `true` if `matrix` is idempotent, and `false` otherwise.

## Constraints

- `1 <= N <= 1000`, where `N` is the number of rows
- Every row has `N` entries
- `-100 <= matrix[i][j] <= 100`
