def max_flow(capacity: list[list[int]], source: int, sink: int) -> int:
    # Wrong on purpose: depth-first routes, and flow is never given back through reverse links.
    n = len(capacity)
    residual = [row[:] for row in capacity]
    sent = [[0] * n for _ in range(n)]
    parent = [-1] * n

    def dfs(u, seen):
        if u == sink:
            return True
        seen[u] = True
        for v in [w for w in range(n) if residual[u][w] > 0]:
            if not seen[v] and dfs(v, seen):
                parent[v] = u
                return True
        return False

    total = 0
    while True:
        seen = [False] * n
        if not dfs(source, seen):
            return total
        route = [sink]
        while route[-1] != source:
            route.append(parent[route[-1]])
        route.reverse()
        push = min(residual[u][v] for u, v in zip(route, route[1:]))
        for u, v in zip(route, route[1:]):
            residual[u][v] -= push
            sent[u][v] += push
        total += push
