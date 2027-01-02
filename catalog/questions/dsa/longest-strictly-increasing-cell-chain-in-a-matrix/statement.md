You are given a grid of integers `mat` with `m` rows and `n` columns. Values may repeat.

Start on any cell. One jump takes you to another cell in the same row or the same column, at any distance, as long as its value is strictly larger than the one you leave.

<figure data-figure="question"></figure>

Return the most cells one walk can visit, counting the cell you start on.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `-10^5 <= mat[i][j] <= 10^5`
