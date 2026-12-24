You are given a grid of integers, `points`, with `m` rows and `n` columns. Pick exactly one cell in every row.

Each cell you pick adds its value to your score. Moving sideways costs points: if you pick column `c1` in one row and column `c2` in the next, you lose `abs(c1 - c2)` points.

Return the largest score you can get. It can be too large for a 32-bit integer.

The picture shows one way to pick, with what each move costs.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `0 <= points[r][c] <= 10^5`
