def min_product_path(n: int, edges: list[list[int]], src: int, dest: int) -> int:
    # Wrong on purpose: at each node, only the lightest unvisited edge is followed.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((w, v))
    node, prod = src, 1
    visited = {src}
    while node != dest:
        options = [(w, v) for w, v in adj[node] if v not in visited]
        if not options:
            return -1
        w, v = min(options)
        prod *= w
        visited.add(v)
        node = v
    return prod
