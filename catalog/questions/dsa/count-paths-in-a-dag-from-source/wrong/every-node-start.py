def count_paths(n: int, edges: list[list[int]], source: int) -> int:
    # Wrong on purpose: every node with no edge into it starts with one way, not only the source.
    MOD = 1000000007
    adj = [[] for _ in range(n + 1)]
    indeg = [0] * (n + 1)
    for a, b in edges:
        adj[a].append(b)
        indeg[b] += 1
    roots = [v for v in range(1, n + 1) if indeg[v] == 0]
    ways = [0] * (n + 1)
    for v in roots:
        ways[v] = 1
    order = list(roots)
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        for w in adj[v]:
            indeg[w] -= 1
            if indeg[w] == 0:
                order.append(w)
    for v in order:
        for w in adj[v]:
            ways[w] = (ways[w] + ways[v]) % MOD
    return sum(ways) % MOD
