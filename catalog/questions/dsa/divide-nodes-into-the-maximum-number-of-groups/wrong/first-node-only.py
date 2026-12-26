def magnificent_sets(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: searches outward only from the first node of each piece.
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    seen = [False] * (n + 1)
    total = 0
    for start in range(1, n + 1):
        if seen[start]:
            continue
        dist = [-1] * (n + 1)
        dist[start] = 0
        queue = [start]
        for v in queue:
            for w in adj[v]:
                if dist[w] == -1:
                    dist[w] = dist[v] + 1
                    queue.append(w)
                elif dist[w] == dist[v]:
                    return -1
        for v in queue:
            seen[v] = True
        groups = dist[queue[-1]] + 1
        total += groups
    return total
