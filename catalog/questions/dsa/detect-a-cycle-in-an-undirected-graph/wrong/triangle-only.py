def has_cycle(adj: list[list[int]]) -> bool:
    for u in range(len(adj)):
        for v in adj[u]:
            for w in adj[u]:
                if v < w and w in adj[v]:
                    return True
    return False
