You are given a grid of integers, none below 0, with `m` rows and `n` columns, and an integer `k`.

Each cell (a, b) has a **corner value**. It is the XOR of every number in the rectangle that starts at the top-left cell (0, 0) and ends at cell (a, b), both included. XOR (`^`) is the bitwise exclusive-or.

<figure data-figure="question"></figure>

Return the `k`th largest corner value, where 1 means the largest. Every cell counts on its own, so two cells with the same corner value take two places in the ranking.

## Constraints

- `m == matrix.length`
- `n == matrix[i].length`
- `1 <= m, n <= 1000`
- `0 <= matrix[i][j] <= 10^6`
- `1 <= k <= m * n`
