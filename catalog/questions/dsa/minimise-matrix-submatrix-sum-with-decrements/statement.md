You are given a matrix `mat` with `n` rows and `m` columns, and an integer `k`. You may make at most `k` decrements. Each one lowers a single cell by 1. You may lower the same cell many times, but no cell can go below 0.

A **submatrix** is any block of consecutive rows and consecutive columns, from a single cell up to the whole matrix. Its sum is the total of its cells. The **grand total** is the sum of every submatrix, all added together.

Choose the decrements so that the grand total is as small as possible. Return that smallest grand total modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m <= 500`
- `0 <= k <= 10^12`
- `1 <= mat[i][j] <= 10^6`
