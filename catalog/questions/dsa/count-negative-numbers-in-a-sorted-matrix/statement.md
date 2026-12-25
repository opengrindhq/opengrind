You are given a grid of integers with `m` rows and `n` columns. Values never increase as you go right along a row, and never increase as you go down a column. Neighbouring cells may be equal.

Return how many cells hold a negative number. Zero is not negative.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 100`
- `-100 <= grid[i][j] <= 100`
- Aim for time that grows with `m + n` rather than `m * n`.
