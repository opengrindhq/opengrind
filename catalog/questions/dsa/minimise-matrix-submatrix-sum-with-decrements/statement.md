You are given a matrix `mat` with `n` rows and `m` columns, and a whole number `k`. You may make at most `k` single-unit decrements. Each decrement lowers one cell by 1, and no cell can go below 0. You may spread the decrements over any cells, and you may use fewer than `k`.

A submatrix is any block of consecutive rows and consecutive columns. Its sum is the total of its cells. Add up the sums of every submatrix to get a grand total, then choose the decrements so that this grand total is as small as possible.

Return that smallest grand total, taken modulo `10^9 + 7`.

## Constraints

- `1 <= n, m <= 500`
- `0 <= k <= 10^12`
- `1 <= mat[i][j] <= 10^6`
