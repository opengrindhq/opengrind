def total_travel(n: int, edges: list[list[int]], battles: list[int]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    parent = [0] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for x in order:
        for y in adj[x]:
            if not seen[y]:
                seen[y] = True
                parent[y] = x
                depth[y] = depth[x] + 1
                order.append(y)
    total = 0
    cur = 0
    for b in battles:
        a, c = cur, b
        while depth[a] > depth[c]:
            a = parent[a]
            total += 1
        while depth[c] > depth[a]:
            c = parent[c]
            total += 1
        while a != c:
            a = parent[a]
            c = parent[c]
            total += 2
        cur = b
    return total
