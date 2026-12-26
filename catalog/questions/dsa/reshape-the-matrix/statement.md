You are given `mat`, a grid of integers with `m` rows and `n` columns, and two integers `r` and `c`. Values may repeat.

Build a grid with `r` rows and `c` columns that holds the same numbers in the same reading order. Reading order goes along each row from left to right, starting with the top row.

<figure data-figure="question"></figure>

If `r * c` is not equal to `m * n`, the numbers don't fit exactly, so return `mat` unchanged.

## Constraints

- `1 <= m, n <= 100`
- `-1000 <= mat[i][j] <= 1000`
- `1 <= r, c <= 300`
