def total_travel(n: int, edges: list[list[int]], battles: list[int]) -> int:
    # Wrong on purpose: adds each battle's depth, as if the king walked back to the root every time.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    depth = [-1] * n
    depth[0] = 0
    queue = [0]
    for x in queue:
        for y in adj[x]:
            if depth[y] < 0:
                depth[y] = depth[x] + 1
                queue.append(y)
    return sum(depth[b] for b in battles)
