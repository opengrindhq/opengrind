A binary matrix `mat` has `m` rows and `n` columns. Each cell holds `0` or `1`.

A line is a run of neighbouring cells that all hold `1`. It goes straight in one of four directions:

- across a row
- down a column
- down and to the right
- down and to the left

A single `1` on its own is a line of length 1.

<figure data-figure="question"></figure>

Return the length of the longest line. If the matrix holds no `1`, return `0`.

## Constraints

- `1 <= m, n <= 10^4`
- `1 <= m * n <= 10^4`
