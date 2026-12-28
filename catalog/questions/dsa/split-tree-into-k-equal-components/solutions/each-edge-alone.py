def can_split_equal(adj: list[list[int]], k: int) -> bool:
    n = len(adj)
    if n % k != 0:
        return False
    need = n // k
    edges = [(a, b) for a in range(n) for b in adj[a] if a < b]
    cuts = 0
    for a, b in edges:
        # Collect the nodes on b's side of the edge, never stepping back over it.
        side = []
        todo = [(b, a)]
        while todo:
            u, came = todo.pop()
            side.append(u)
            todo += [(v, u) for v in adj[u] if v != came]
        count = len(side)
        rest = count % need
        if rest == 0:
            cuts += 1
    return cuts == k - 1
