def collect_balls(colours: str, edges: list[list[int]], start: int, finish: int) -> int:
    n = len(colours)
    bit = {'R': 1, 'G': 2, 'B': 4}
    own = [bit[c] for c in colours]
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Root the tree at finish: parent[v] is the next step toward finish.
    parent = [-1] * n
    seen = [False] * n
    seen[finish] = True
    order = [finish]
    for v in order:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                order.append(w)
    # Mark the route from start up to finish: its edges are walked once.
    on_route = [False] * n
    v = start
    while True:
        on_route[v] = True
        if v == finish:
            break
        v = parent[v]
    INF = float('inf')
    # best[v][m]: cheapest walk inside v's branch that enters v and collects exactly colour set m.
    best = [None] * n
    for v in reversed(order):
        cur = [INF] * 8
        cur[own[v]] = 0
        for c in adj[v]:
            if c == parent[v]:
                continue
            if on_route[c]:
                options = [(m, 1 + best[c][m]) for m in range(8) if best[c][m] < INF]
            else:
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
    walk = best[finish][7]
    if walk == INF:
        return -1
    return 3 + int(walk)
