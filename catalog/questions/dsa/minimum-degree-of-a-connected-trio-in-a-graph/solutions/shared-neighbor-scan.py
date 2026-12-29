def min_trio_degree(n: int, edges: list[list[int]]) -> int:
    adj = [set() for _ in range(n + 1)]
    for x, y in edges:
        adj[x].add(y)
        adj[y].add(x)
    deg = [len(s) for s in adj]
    # Neighbors sorted by degree: the first one that also touches the other end is the cheapest third node.
    by_degree = [sorted(s, key=deg.__getitem__) for s in adj]
    best = -1
    for u, v in edges:
        third = 0  # nodes start at 1, so 0 means no third node yet
        for w in by_degree[u]:
            if w in adj[v]:
                third = w
                break
        if third != 0:
            total = deg[u] + deg[v] + deg[third]
            # The three edges inside the trio are each in the total twice.
            d = total - 6
            if best == -1 or d < best:
                best = d
    return best
