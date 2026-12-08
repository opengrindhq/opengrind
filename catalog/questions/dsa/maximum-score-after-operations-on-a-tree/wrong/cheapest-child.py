def maximum_score_after_operations(edges: list[list[int]], values: list[int]) -> int:
    # Wrong on purpose: a node with several children is taken to need only the cheapest child's part covered.
    n = len(values)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for v in order:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                order.append(w)
    child_min = [float("inf")] * n
    child_count = [0] * n
    keep = [0] * n
    for v in reversed(order):
        if child_count[v] == 0:
            keep[v] = values[v]
        else:
            keep[v] = min(values[v], child_min[v])
        if v != 0:
            child_min[parent[v]] = min(child_min[parent[v]], keep[v])
            child_count[parent[v]] += 1
    return sum(values) - keep[0]
