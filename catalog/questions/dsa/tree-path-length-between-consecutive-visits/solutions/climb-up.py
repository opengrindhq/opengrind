def total_travel(n: int, edges: list[list[int]], battles: list[int]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Walk out from the root once, noting each node's parent and depth.
    parent = [0] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for node in order:
        for near in adj[node]:
            if not seen[near]:
                seen[near] = True
                parent[near] = node
                depth[near] = depth[node] + 1
                order.append(near)

    total = 0
    cur = 0
    for b in battles:
        x, y = cur, b
        leg = 0
        while depth[x] > depth[y]:
            x = parent[x]
            leg += 1
        while depth[y] > depth[x]:
            y = parent[y]
            leg += 1
        while x != y:
            x = parent[x]
            y = parent[y]
            leg += 2
        total += leg
        cur = b
    return total
