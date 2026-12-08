def min_flips(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts every mismatched cell, so each mismatched pair is counted twice.
    m, n = len(grid), len(grid[0])
    rows = sum(row[j] != row[n - 1 - j] for row in grid for j in range(n))
    cols = sum(grid[i][j] != grid[m - 1 - i][j] for i in range(m) for j in range(n))
    return min(rows, cols)
