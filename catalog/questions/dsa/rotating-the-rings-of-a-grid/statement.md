You are given a grid of integers with `m` rows and `n` columns, where `m` and `n` are both even. The grid is made of nested rings. The outer ring is the border. The next ring is the border one cell in from every side, and so on, until the innermost ring is reached.

One turn moves every ring one step counter-clockwise. Each value moves to the next spot counter-clockwise around its own ring, so the value in the top-left corner of a ring moves down to the bottom-left corner. Values never leave their ring.

Return the grid after `k` turns.

## Constraints

- `2 <= m, n <= 50`
- `m` and `n` are both even
- `1 <= grid[i][j] <= 5000`
- `1 <= k <= 10^9`
