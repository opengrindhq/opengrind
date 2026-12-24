def min_total_distance(grid):
    m, n = len(grid), len(grid[0])
    homes = [(r, c) for r in range(m) for c in range(n) if grid[r][c] == 1]
    best = None
    for r in range(m):
        for c in range(n):
            down = sum(abs(hr - r) for hr, hc in homes)
            across = sum(abs(hc - c) for hr, hc in homes)
            total = down + across
            if best is None or total < best:
                best = total
    return best
