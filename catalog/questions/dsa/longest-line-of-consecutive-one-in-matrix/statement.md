A binary matrix `mat` has `m` rows and `n` columns. Each cell holds `0` or `1`.

A line of ones is a run of consecutive cells, all holding `1`, that lies in one of four directions: across a row, down a column, down and to the right, or down and to the left. A single `1` on its own is a line of length one.

Return the length of the longest line of ones. If the matrix holds no ones, return `0`.

## Constraints

- `1 <= m, n <= 10^4`
- `1 <= m * n <= 10^4`
- Each cell is `0` or `1`.
