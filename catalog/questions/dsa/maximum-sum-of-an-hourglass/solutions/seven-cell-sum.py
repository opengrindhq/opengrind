def max_sum(grid):
    m, n = len(grid), len(grid[0])
    best = 0  # every cell is at least 0, so no hourglass total is below 0
    for r in range(m - 2):
        for c in range(n - 2):
            total = (grid[r][c] + grid[r][c + 1] + grid[r][c + 2]
                     + grid[r + 1][c + 1]
                     + grid[r + 2][c] + grid[r + 2][c + 1] + grid[r + 2][c + 2])
            best = max(best, total)
    return best
