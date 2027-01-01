def construct_grid_layout(n, edges):
    # Wrong on purpose: takes any other corner as the second one, whichever side it is on.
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

    if any(len(a) == 1 for a in adj):
        # A grid with one row or one column is a path: walk it from one end.
        line, prev, cur = [], -1, next(v for v in range(n) if len(adj[v]) == 1)
        while True:
            line.append(cur)
            nxt = [w for w in adj[cur] if w != prev]
            if not nxt:
                break
            prev, cur = cur, nxt[0]
        return [line]

    corner = next(v for v in range(n) if len(adj[v]) == 2)
    dist_a = bfs(corner)
    farthest = max(dist_a)                                 # (rows - 1) + (columns - 1)
    total = farthest + 2                                   # rows + columns
    diff = int(round((total * total - 4 * n) ** 0.5))      # columns - rows
    cols = (total + diff) // 2
    rows = n // cols
    other = next(v for v in range(n) if len(adj[v]) == 2 and v != corner)
    dist_b = bfs(other)
    grid = [[0] * cols for _ in range(rows)]
    for v in range(n):
        col = (dist_a[v] - dist_b[v] + cols - 1) // 2
        row = dist_a[v] - col
        grid[row][col] = v
    return grid
