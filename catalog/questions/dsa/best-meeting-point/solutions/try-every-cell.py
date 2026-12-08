def min_total_distance(grid):
    m, n = len(grid), len(grid[0])
    homes = [(r, c) for r in range(m) for c in range(n) if grid[r][c] == 1]
    best = None
    for r in range(m):
        for c in range(n):
            total = sum(abs(hr - r) + abs(hc - c) for hr, hc in homes)
            if best is None or total < best:
                best = total
    return best
