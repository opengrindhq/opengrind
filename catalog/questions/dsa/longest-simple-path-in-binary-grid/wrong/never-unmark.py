def longest_simple_path(grid, sx, sy, dx, dy):
    # Wrong on purpose: a cell stays marked after the walk has stepped back out of it.
    n = len(grid)
    m = len(grid[0])
    if grid[sx][sy] == 0 or grid[dx][dy] == 0:
        return -1
    visited = [[False] * m for _ in range(n)]
    best = -1

    def walk(x, y, steps):
        nonlocal best
        if x == dx and y == dy:
            best = max(best, steps)
            return
        visited[x][y] = True
        for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            if 0 <= nx < n and 0 <= ny < m and grid[nx][ny] == 1 and not visited[nx][ny]:
                walk(nx, ny, steps + 1)

    walk(sx, sy, 0)
    return best
