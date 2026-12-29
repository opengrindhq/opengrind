def min_operations_queries(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    depth = [0] * n
    parent = [0] * n
    weight = [0] * n  # weight[v] is the weight of the edge from v up to its parent
    seen = [False] * n
    seen[0] = True
    order = [0]
    for v in order:
        for u, w in adj[v]:
            if not seen[u]:
                seen[u] = True
                parent[u] = v
                weight[u] = w
                depth[u] = depth[v] + 1
                order.append(u)

    answers = []
    for a, b in queries:
        x, y = a, b
        path = []  # the lower end of each edge passed
        counts = [0] * 27
        kept = 0  # the most common weight so far
        changes = 0
        while x != y:
            if depth[x] >= depth[y]:
                node = x
                x = parent[x]
            else:
                node = y
                y = parent[y]
            path.append(node)
            w = weight[node]
            counts[w] += 1
            if counts[w] > counts[kept]:
                kept = w
            changes = len(path) - counts[kept]
        answers.append(changes)
    return answers
