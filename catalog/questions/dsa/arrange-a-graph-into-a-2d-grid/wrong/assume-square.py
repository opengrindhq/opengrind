def construct_grid_layout(n, edges):
    # Wrong on purpose: assumes the grid is a square.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    def bfs(start):
        dist = [-1] * n
        dist[start] = 0
        queue = [start]
        for x in queue:
            for y in adj[x]:
                if dist[y] < 0:
                    dist[y] = dist[x] + 1
                    queue.append(y)
        return dist

    corner = next(v for v in range(n) if len(adj[v]) == 2)
    dist_a = bfs(corner)
    cols = int(round(n ** 0.5))
    rows = n // cols
    other = next(v for v in range(n) if len(adj[v]) == 2 and dist_a[v] == cols - 1)
    dist_b = bfs(other)
    grid = [[0] * cols for _ in range(rows)]
    for v in range(n):
        j = (dist_a[v] - dist_b[v] + cols - 1) // 2
        grid[dist_a[v] - j][j] = v
    return grid
