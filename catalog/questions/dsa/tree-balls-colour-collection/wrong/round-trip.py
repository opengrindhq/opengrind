def collect_balls(colours: str, edges: list[list[int]], start: int, finish: int) -> int:
    # Wrong on purpose: treats the walk as a loop back to start, so every edge is walked twice.
    n = len(colours)
    bit = {'R': 1, 'G': 2, 'B': 4}
    own = [bit[c] for c in colours]
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    parent = [-1] * n
    seen = [False] * n
    seen[start] = True
    order = [start]
    for v in order:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                order.append(w)
    INF = float('inf')
    best = [None] * n
    for v in reversed(order):
        cur = [INF] * 8
        cur[own[v]] = 0
        for c in adj[v]:
            if c == parent[v]:
                continue
            options = [(0, 0)] + [(m, 2 + best[c][m]) for m in range(8) if best[c][m] < INF]
            new = [INF] * 8
            for a in range(8):
                if cur[a] == INF:
                    continue
                for m, cost in options:
                    if cur[a] + cost < new[a | m]:
                        new[a | m] = cur[a] + cost
            cur = new
        best[v] = cur
    walk = best[start][7]
    if walk == INF:
        return -1
    return 3 + int(walk)
