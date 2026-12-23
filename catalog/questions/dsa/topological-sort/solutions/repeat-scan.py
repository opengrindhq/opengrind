def topological_order(adj: list[list[int]]) -> list[int]:
    n = len(adj)
    unplaced = list(range(n))
    order = []
    while unplaced:
        pointed_at = [False] * n  # does an unplaced node point to this one?
        for u in unplaced:
            for v in adj[u]:
                pointed_at[v] = True
        held = [u for u in unplaced if pointed_at[u]]
        free = [u for u in unplaced if not pointed_at[u]]
        node = free[0]  # with no cycles, some node is always free
        order.append(node)
        unplaced.remove(node)
    return order
