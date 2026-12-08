def max_sum(grid):
    # Wrong on purpose: the loop stops one row early, so the hourglass at the bottom-most position is never checked.
    m, n = len(grid), len(grid[0])
    best = 0
    for r in range(m - 3):
        for c in range(n - 2):
            total = (grid[r][c] + grid[r][c + 1] + grid[r][c + 2] + grid[r + 1][c + 1]
                     + grid[r + 2][c] + grid[r + 2][c + 1] + grid[r + 2][c + 2])
            best = max(best, total)
    return best
