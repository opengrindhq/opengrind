You are given a grid with `m` rows and `n` columns. Each cell is either empty (0) or an obstacle (1). You can step up, down, left or right, one cell at a time. Stepping onto an obstacle is allowed, but it uses up one of your removals, because that obstacle is taken out of the grid for good. Each step counts, including the steps onto obstacles.

You may use at most `k` removals in total. Return the fewest steps needed to go from the top-left cell to the bottom-right cell. If it cannot be done with at most `k` removals, return -1.

## Constraints

- `1 <= m, n <= 40`
- `1 <= k <= m * n`
- Each `grid[i][j]` is 0 or 1.
- `grid[0][0] = 0` and `grid[m - 1][n - 1] = 0`
