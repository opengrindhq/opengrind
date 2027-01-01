def count_nodes(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for u in order:
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                order.append(v)
    children = [0] * n
    for v in range(1, n):
        children[parent[v]] += 1
    count = 0
    for v in range(1, n):
        mine = children[v]
        above = children[parent[v]]
        if mine > above:
            count += 1
    return count
