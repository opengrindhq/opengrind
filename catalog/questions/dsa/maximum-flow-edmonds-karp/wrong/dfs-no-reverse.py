def max_flow(capacity: list[list[int]], source: int, sink: int) -> int:
    # Wrong on purpose: depth-first routes, and flow is never given back through reverse links.
    n = len(capacity)
    residual = [row[:] for row in capacity]
    parent = [-1] * n

    def dfs(u, seen):
        if u == sink:
            return True
        seen[u] = True
        for v in range(n):
            if not seen[v] and residual[u][v] > 0 and dfs(v, seen):
                parent[v] = u
                return True
        return False

    total = 0
    while True:
        seen = [False] * n
        if not dfs(source, seen):
            return total
        push = None
        v = sink
        while v != source:
            u = parent[v]
            push = residual[u][v] if push is None else min(push, residual[u][v])
            v = u
        v = sink
        while v != source:
            u = parent[v]
            residual[u][v] -= push
            v = u
        total += push
