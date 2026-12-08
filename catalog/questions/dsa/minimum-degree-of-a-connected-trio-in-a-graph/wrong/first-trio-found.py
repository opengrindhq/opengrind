def min_trio_degree(n: int, edges: list[list[int]]) -> int:
    adj = [set() for _ in range(n + 1)]
    for u, v in edges:
        adj[u].add(v)
        adj[v].add(u)
    # Wrong on purpose: returns the first trio it finds instead of comparing all of them.
    for u, v in edges:
        for w in adj[u] & adj[v]:
            return len(adj[u]) + len(adj[v]) + len(adj[w]) - 6
    return -1
