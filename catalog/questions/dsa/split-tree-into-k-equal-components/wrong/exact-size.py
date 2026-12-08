def can_split_equal(adj: list[list[int]], k: int) -> bool:
    # Wrong on purpose: a cut only counts when the lower part holds exactly one piece.
    n = len(adj)
    if n % k != 0:
        return False
    need = n // k
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    while todo:
        u = todo.pop()
        order.append(u)
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                todo.append(v)
    size = [1] * n
    cuts = 0
    for u in reversed(order):
        if u != 0 and size[u] == need:
            cuts += 1
        if parent[u] >= 0:
            size[parent[u]] += size[u]
    return cuts == k - 1
