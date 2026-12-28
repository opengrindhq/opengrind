def can_split_equal(adj: list[list[int]], k: int) -> bool:
    n = len(adj)
    if n % k != 0:
        return False
    need = n // k
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    # Walk outward from node 0, so every node is listed after its parent.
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
    # Read backwards, every node comes after all the nodes below it.
    for u in reversed(order):
        p = parent[u]
        below = size[u]  # complete: u and everything under it
        rest = below % need
        if u != 0 and rest == 0:
            cuts += 1
        if p >= 0:
            size[p] += below
    return cuts == k - 1
