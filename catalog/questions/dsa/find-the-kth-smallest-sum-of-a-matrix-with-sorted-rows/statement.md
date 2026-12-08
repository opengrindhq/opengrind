You are given a matrix `mat` with `m` rows and `n` columns. Every row is sorted from smallest to largest, though repeated values are allowed.

Choose exactly one number from each row. Adding the chosen numbers gives one sum. Each different way of choosing counts as its own sum, so two choices that give the same total are two sums.

Return the `k`th smallest of all these sums, counting repeats. The 1st smallest is the least sum.

## Constraints

- `1 <= m, n <= 40`
- `1 <= mat[i][j] <= 5000`
- `mat[i]` is sorted in non-decreasing order.
- `1 <= k <= 200`
- `k` is at most the number of ways to choose one number from each row.
