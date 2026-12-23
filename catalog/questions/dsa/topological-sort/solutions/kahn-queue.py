def topological_order(adj: list[list[int]]) -> list[int]:
    n = len(adj)
    in_count = [0] * n
    for targets in adj:
        for v in targets:
            in_count[v] += 1
    # The part of order from head on is the queue of free nodes.
    order = [u for u in range(n) if in_count[u] == 0]
    head = 0
    while head < len(order):
        u = order[head]
        head += 1
        for v in adj[u]:
            in_count[v] -= 1
            if in_count[v] == 0:
                order.append(v)
    return order
