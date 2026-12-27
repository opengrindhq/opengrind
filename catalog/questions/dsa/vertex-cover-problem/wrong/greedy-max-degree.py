def minimum_vertex_cover(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: keep taking the node with the most uncovered edges, never looking ahead.
    adj = [set() for _ in range(n + 1)]
    for a, b in edges:
        adj[a].add(b)
        adj[b].add(a)
    count = 0
    while True:
        v = max(range(1, n + 1), key=lambda x: len(adj[x]))
        most = len(adj[v])
        if most == 0:
            return count
        for u in adj[v]:
            adj[u].discard(v)
        adj[v].clear()
        count += 1
