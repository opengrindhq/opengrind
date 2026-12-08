You are given a grid of integers with `m` rows and `n` columns. You start with 0 points.

From each row you must pick exactly one cell. Picking the cell at row `r`, column `c` adds `points[r][c]` to your score.

Between two rows that sit next to each other, you lose points for moving sideways. If you pick column `c1` in row `r` and column `c2` in row `r + 1`, your score drops by `abs(c1 - c2)`.

Return the largest score you can reach.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `0 <= points[r][c] <= 10^5`
