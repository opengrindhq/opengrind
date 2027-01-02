def longest_simple_path(grid, sx, sy, dx, dy):
    n = len(grid)
    m = len(grid[0])
    if grid[sx][sy] == 0 or grid[dx][dy] == 0:
        return -1
    best = -1

    def walk(route):
        # The route holds every cell used so far, and its last cell is where we stand.
        nonlocal best
        x, y = route[-1]
        if x == dx and y == dy:
            steps = len(route) - 1
            best = max(best, steps)
            return
        for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            if 0 <= nx < n and 0 <= ny < m and grid[nx][ny] == 1 and (nx, ny) not in route:
                walk(route + [(nx, ny)])

    walk([(sx, sy)])
    return best
