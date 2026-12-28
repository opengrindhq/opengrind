def weighted_tree_query_sum(n: int, edges: list[list[int]], queries: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    children = [[] for _ in range(n)]
    parent = [-1] * n
    weight = [0] * n
    depth = [0] * n
    dist = [0] * n
    stack = [0]
    while stack:
        u = stack.pop()
        for v, w in adj[u]:
            if v != parent[u]:
                parent[v] = u
                weight[v] = w
                depth[v] = depth[u] + 1
                dist[v] = dist[u] + w
                children[u].append(v)
                stack.append(v)
    total = 0
    for kind, x, y, w in queries:
        if kind == 1:
            child = x if parent[x] == y else y
            change = w - weight[child]
            weight[child] = w
            below = [child]
            for node in below:
                dist[node] += change
                below.extend(children[node])
        else:
            a, b = x, y
            while a != b:
                if depth[a] >= depth[b]:
                    a = parent[a]
                else:
                    b = parent[b]
            meet = a
            answer = dist[x] + dist[y] - 2 * dist[meet]
            total += answer
    return total
