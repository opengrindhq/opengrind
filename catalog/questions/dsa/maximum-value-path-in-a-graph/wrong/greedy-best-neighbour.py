def max_value_path(values: list[int], edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: from each start, always step to the neighbour with the largest value.
    n = len(values)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
    best = max(values)
    for s in range(n):
        total = values[s]
        node = s
        for _ in range(k):
            if not adj[node]:
                break
            node = max(adj[node], key=lambda v: values[v])
            total += values[node]
            best = max(best, total)
    return best
