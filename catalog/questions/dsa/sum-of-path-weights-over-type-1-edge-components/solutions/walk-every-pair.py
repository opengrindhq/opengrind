def sum_good_paths(n: int, edges: list[list[int]]) -> int:
    MOD = 10**9 + 7
    adj = [[] for _ in range(n + 1)]
    for u, v, kind, w in edges:
        if kind == 1:
            adj[u].append((v, w))
            adj[v].append((u, w))
    total = 0
    for s in range(1, n + 1):
        dist = [-1] * (n + 1)  # -1: not reached by type 1 edges
        dist[s] = 0
        stack = [s]
        while stack:
            x = stack.pop()
            for y, w in adj[x]:
                if dist[y] < 0:
                    dist[y] = dist[x] + w
                    stack.append(y)
        added = 0
        for t in range(s + 1, n + 1):  # only larger numbers, so each pair counts once
            if dist[t] >= 0:
                added += dist[t]
        total += added
    return total % MOD
