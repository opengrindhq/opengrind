def finish_order(n: int, pairs: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the racers free at the start are counted for uniqueness.
    adj = [[] for _ in range(n)]
    indeg = [0] * n
    for a, b in pairs:
        adj[a].append(b)
        indeg[b] += 1
    starts = sum(1 for i in range(n) if indeg[i] == 0)
    free = [i for i in range(n) if indeg[i] == 0]
    order = []
    while free:
        node = free.pop()
        order.append(node)
        for nxt in adj[node]:
            indeg[nxt] -= 1
            if indeg[nxt] == 0:
                free.append(nxt)
    if len(order) < n:
        return [0, -1, -1]
    if starts > 1:
        return [2, -1, -1]
    return [1, order[0], order[-1]]
