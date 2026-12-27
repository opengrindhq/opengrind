You are given a matrix `mat` with `m` rows and `n` columns. Each row is sorted from smallest to largest.

Choose exactly one number from each row and add the chosen numbers up. Every way of choosing gives one sum. Choices that take different positions count as separate sums, even when the numbers and the totals are equal.

<figure data-figure="question"></figure>

Return the `k`th smallest of all these sums, counting repeats. For `k = 1`, that is the smallest sum.

## Constraints

- `1 <= m, n <= 40`
- `mat[i][j]` is an integer, and `1 <= mat[i][j] <= 5000`. A row may repeat a number.
- `1 <= k <= 200`
- `k` is at most the number of ways to choose one number from each row.
