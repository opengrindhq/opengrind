def min_flips(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    rows = 0
    for row in grid:
        for j in range(n // 2):
            if row[j] != row[n - 1 - j]:
                rows += 1
    cols = 0
    for j in range(n):
        for i in range(m // 2):
            if grid[i][j] != grid[m - 1 - i][j]:
                cols += 1
    return min(rows, cols)
