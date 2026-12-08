def is_possible(n: int, edges: list[list[int]]) -> bool:
    # Wrong on purpose: a joined pair is treated as a dead end, with no third node tried.
    adj = [set() for _ in range(n + 1)]
    for a, b in edges:
        adj[a].add(b)
        adj[b].add(a)
    odd = [v for v in range(1, n + 1) if len(adj[v]) % 2 == 1]
    if not odd:
        return True
    if len(odd) == 2:
        return odd[1] not in adj[odd[0]]
    if len(odd) == 4:
        a, b, c, d = odd
        return ((b not in adj[a] and d not in adj[c])
                or (c not in adj[a] and d not in adj[b])
                or (d not in adj[a] and c not in adj[b]))
    return False
