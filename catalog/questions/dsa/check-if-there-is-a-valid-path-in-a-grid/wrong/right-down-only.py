def has_valid_path(grid: list[list[int]]) -> bool:
    # Wrong on purpose: only steps right or down, so a route that turns back up or left is never found.
    LEFT, RIGHT, UP, DOWN = 4, 8, 1, 2
    OPEN = (0, 12, 3, 6, 10, 5, 9)
    m, n = len(grid), len(grid[0])
    reach = [[False] * n for _ in range(m)]
    reach[0][0] = True
    for r in range(m):
        for c in range(n):
            if not reach[r][c]:
                continue
            if c + 1 < n and OPEN[grid[r][c]] & RIGHT and OPEN[grid[r][c + 1]] & LEFT:
                reach[r][c + 1] = True
            if r + 1 < m and OPEN[grid[r][c]] & DOWN and OPEN[grid[r + 1][c]] & UP:
                reach[r + 1][c] = True
    return reach[m - 1][n - 1]
