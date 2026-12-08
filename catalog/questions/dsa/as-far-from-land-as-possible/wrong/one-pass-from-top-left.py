def max_distance(grid: list[list[int]]) -> int:
    # Wrong on purpose: one pass from the top left, looking only at the cells above and to the left.
    n = len(grid)
    INF = 10**9
    dist = [[INF] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 1:
                dist[r][c] = 0
                continue
            if r > 0:
                dist[r][c] = min(dist[r][c], dist[r - 1][c] + 1)
            if c > 0:
                dist[r][c] = min(dist[r][c], dist[r][c - 1] + 1)
    finite = [dist[r][c] for r in range(n) for c in range(n) if grid[r][c] == 0 and dist[r][c] < INF]
    return max(finite, default=-1)
