def second_minimum(n: int, edges: list[list[int]], time: int, change: int) -> int:
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Intersections reachable with exactly k roads, for k = 0, 1, 2, ... until two road counts reach n.
    reachable = {1}
    counts = []
    k = 0
    while len(counts) < 2:
        if n in reachable:
            counts.append(k)
        reachable = {v for u in reachable for v in adj[u]}
        k += 1
    t = 0
    for _ in range(counts[1]):
        if (t // change) % 2 == 1:
            t = (t // change + 1) * change
        t += time
    return t
