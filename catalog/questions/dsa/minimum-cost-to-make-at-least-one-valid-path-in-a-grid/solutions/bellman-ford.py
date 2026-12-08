def min_cost(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    dirs = [(0, 1), (0, -1), (1, 0), (-1, 0)]
    dist = [[float("inf")] * n for _ in range(m)]
    dist[0][0] = 0

    for _ in range(m * n):
        new_dist = [row[:] for row in dist]
        changed = False
        for r in range(m):
            for c in range(n):
                if dist[r][c] == float("inf"):
                    continue
                cur_dir = grid[r][c]
                for d_idx, (dr, dc) in enumerate(dirs, 1):
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < m and 0 <= nc < n:
                        weight = 0 if cur_dir == d_idx else 1
                        if dist[r][c] + weight < new_dist[nr][nc]:
                            new_dist[nr][nc] = dist[r][c] + weight
                            changed = True
        dist = new_dist
        if not changed:
            break

    return int(dist[m - 1][n - 1])
