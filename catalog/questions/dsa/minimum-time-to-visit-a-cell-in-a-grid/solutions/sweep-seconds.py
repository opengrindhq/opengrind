def minimum_time(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    limit = max(max(row) for row in grid) + 2 * m * n + 2
    # reach: every cell you could be standing on at the current second.
    reach = {(0, 0)}
    for t in range(limit):
        if (m - 1, n - 1) in reach:
            return t
        nxt = set()
        for r, c in reach:
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] <= t + 1:
                    nxt.add((nr, nc))
        if not nxt:
            return -1
        reach = nxt
    return -1
