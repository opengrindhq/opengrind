def min_flips(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    row_flips = 0
    for r in range(m):
        for left in range(n // 2):
            right = n - 1 - left
            if grid[r][left] != grid[r][right]:
                row_flips += 1  # one flip fixes this pair and touches no other
    col_flips = 0
    for c in range(n):
        for top in range(m // 2):
            bottom = m - 1 - top
            if grid[top][c] != grid[bottom][c]:
                col_flips += 1
    return min(row_flips, col_flips)
