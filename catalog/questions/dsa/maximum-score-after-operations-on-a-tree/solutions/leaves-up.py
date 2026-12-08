def maximum_score_after_operations(edges: list[list[int]], values: list[int]) -> int:
    n = len(values)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Breadth-first order from the root: every node comes before its children.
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
    # keep[v]: the least total of values that must stay nonzero in v's part of the tree so that every leaf below v is covered.
    child_sum = [0] * n
    child_count = [0] * n
    keep = [0] * n
    for v in reversed(order):
        if child_count[v] == 0:
            keep[v] = values[v]
        else:
            keep[v] = min(values[v], child_sum[v])
        if v != 0:
            child_sum[parent[v]] += keep[v]
            child_count[parent[v]] += 1
    return sum(values) - keep[0]
