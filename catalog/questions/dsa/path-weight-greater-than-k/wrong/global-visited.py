def has_long_path(n: int, edges: list[list[int]], s: int, k: int) -> bool:
    # Wrong on purpose: a vertex stays marked after a branch that used it has finished.
    adj = [[] for _ in range(n)]
    for a, b, c in edges:
        adj[a].append((b, c))
        adj[b].append((a, c))
    seen = [False] * n

    def walk(v: int, total: int) -> bool:
        if total > k:
            return True
        seen[v] = True
        for u, c in adj[v]:
            if not seen[u] and walk(u, total + c):
                return True
        return False

    return walk(s, 0)
