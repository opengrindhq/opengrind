def min_trio_degree(n: int, edges: list[list[int]]) -> int:
    adj = [set() for _ in range(n + 1)]
    for u, v in edges:
        adj[u].add(v)
        adj[v].add(u)
    deg = [len(s) for s in adj]
    # Neighbors sorted by degree: the first one that also touches the other end is the cheapest third node.
    by_degree = [sorted(s, key=deg.__getitem__) for s in adj]
    best = -1
    for u, v in edges:
        for w in by_degree[u]:
            if w in adj[v]:
                candidate = deg[u] + deg[v] + deg[w] - 6
                if best == -1 or candidate < best:
                    best = candidate
                break
    return best
