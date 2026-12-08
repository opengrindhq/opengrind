def weighted_tree_query_sum(n: int, edges: list[list[int]], queries: list[list[int]]) -> int:
    # Wrong on purpose: keep root distances, but an update only changes the lower node's distance.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    parent = [-1] * n
    weight = [0] * n
    dist = [0] * n
    seen = [False] * n
    seen[0] = True
    stack = [0]
    while stack:
        u = stack.pop()
        for v, w in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                weight[v] = w
                dist[v] = dist[u] + w
                stack.append(v)
    total = 0
    for kind, x, y, w in queries:
        if kind == 1:
            c = x if parent[x] == y else y
            dist[c] += w - weight[c]
            weight[c] = w
        else:
            ancestors = set()
            v = x
            while v != -1:
                ancestors.add(v)
                v = parent[v]
            v = y
            while v not in ancestors:
                v = parent[v]
            total += dist[x] + dist[y] - 2 * dist[v]
    return total
