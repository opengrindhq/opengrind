def min_flips(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts every mismatched cell, so each mismatched pair is counted twice.
    m, n = len(grid), len(grid[0])
    row_flips = 0
    for r in range(m):
        for c in range(n):
            partner = n - 1 - c
            if grid[r][c] != grid[r][partner]:
                row_flips += 1
    col_flips = 0
    for col in range(n):
        for row in range(m):
            if grid[row][col] != grid[m - 1 - row][col]:
                col_flips += 1
    return min(row_flips, col_flips)
