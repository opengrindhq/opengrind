def is_possible(n: int, edges: list[list[int]]) -> bool:
    adj = [set() for _ in range(n + 1)]
    for a, b in edges:
        adj[a].add(b)
        adj[b].add(a)
    odd = [v for v in range(1, n + 1) if len(adj[v]) % 2 == 1]
    if not odd:
        return True
    if len(odd) == 2:
        u, v = odd
        if v not in adj[u]:
            return True
        # Both new edges must meet at a third node joined to neither. u and v rule themselves out: they are joined.
        for w in range(1, n + 1):
            free = w not in adj[u] and w not in adj[v]
            if free:
                return True
        return False
    if len(odd) == 4:
        a, b, c, d = odd
        pairings = [[a, b, c, d], [a, c, b, d], [a, d, b, c]]
        for p, q, r, s in pairings:
            free = q not in adj[p] and s not in adj[r]
            if free:
                return True
    return False
