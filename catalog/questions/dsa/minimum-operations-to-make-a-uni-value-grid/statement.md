You are given a grid of integers with `m` rows and `n` columns, and a step size `x`. In one move you may add `x` to any single cell, or subtract `x` from any single cell.

A cell may hold any integer while you work, including zero or a negative number.

Call the grid uniform if every cell holds the same value.

Return the fewest moves needed to make the grid uniform. If no sequence of moves can make it uniform, return `-1`.

## Constraints

- `1 <= m`, `1 <= n`, and `m * n <= 10^5`
- `1 <= x <= 10^4`
- `1 <= grid[i][j] <= 10^4`
