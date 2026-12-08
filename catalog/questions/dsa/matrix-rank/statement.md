Given a matrix with `N` rows and `M` columns, return its rank.

The rank is the largest number of rows that are linearly independent. Rows are linearly independent when the only way to multiply them by numbers and add them up to get the all-zero row is to multiply every one of them by zero. The rank also equals the largest number of linearly independent columns, so either count gives the same answer.

`matrix[i][j]` is the entry in row `i`, column `j`, counting from zero.

## Constraints

- `1 <= N, M <= 500`
- `-10^4 <= matrix[i][j] <= 10^4`
