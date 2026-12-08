def magnificent_sets(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: an edge inside one ring is ignored, so an odd loop is never reported as -1.
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    best = {}
    for start in range(1, n + 1):
        dist = [-1] * (n + 1)
        dist[start] = 0
        queue = [start]
        for v in queue:
            for w in adj[v]:
                if dist[w] == -1:
                    dist[w] = dist[v] + 1
                    queue.append(w)
        key = min(queue)
        best[key] = max(best.get(key, 0), dist[queue[-1]] + 1)
    return sum(best.values())
