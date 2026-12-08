def count_paths(n: int, edges: list[list[int]], source: int) -> int:
    # Wrong on purpose: counts only the paths that stop at a node with no outgoing edges.
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
    total = 0
    def walk(v):
        nonlocal total
        if not adj[v]:
            total += 1
        for w in adj[v]:
            walk(w)
    walk(source)
    return total % 1000000007
