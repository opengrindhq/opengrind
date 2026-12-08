def has_cycle(adj: list[list[int]]) -> bool:
    n = len(adj)
    in_count = [0] * n
    for targets in adj:
        for v in targets:
            in_count[v] += 1
    queue = [0] if in_count[0] == 0 else []
    head = 0
    while head < len(queue):
        u = queue[head]
        head += 1
        for v in adj[u]:
            in_count[v] -= 1
            if in_count[v] == 0:
                queue.append(v)
    return len(queue) < n
