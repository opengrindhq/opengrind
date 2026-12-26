def count_paths(n: int, edges: list[list[int]], source: int) -> int:
    MOD = 1000000007
    adj = [[] for _ in range(n + 1)]
    indeg = [0] * (n + 1)
    for a, b in edges:
        adj[a].append(b)
        indeg[b] += 1
    # The order over the whole graph: every node comes after all the nodes pointing into it.
    order = [v for v in range(1, n + 1) if indeg[v] == 0]
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        for w in adj[v]:
            indeg[w] -= 1
            if indeg[w] == 0:
                order.append(w)
    ways = [0] * (n + 1)
    ways[source] = 1
    for v in order:
        if ways[v] == 0:
            continue
        for w in adj[v]:
            ways[w] = (ways[w] + ways[v]) % MOD
    return sum(ways) % MOD
