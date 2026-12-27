You are given a matrix `mat` with `m` rows and `n` columns. Each row is sorted from smallest to largest, and values may repeat.

Choose exactly one number from each row and add the chosen numbers up. Every way of choosing gives one sum. Two different choices count as two sums, even when their totals are equal.

<figure data-figure="question"></figure>

Return the `k`th smallest of all these sums, counting repeats. For `k = 1`, that is the smallest sum.

## Constraints

- `1 <= m, n <= 40`
- `1 <= mat[i][j] <= 5000`
- `mat[i]` is sorted from smallest to largest, with repeats allowed.
- `1 <= k <= 200`
- `k` is at most the number of ways to choose one number from each row.
