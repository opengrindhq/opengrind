def reachable_counts(n: int, sources: list[int], targets: list[int]) -> list[int]:
    # Wrong on purpose: one visited list is kept for all starts, so earlier searches hide nodes from later ones.
    adj = [[] for _ in range(n)]
    for u, v in zip(sources, targets):
        adj[u].append(v)
    seen = [False] * n
    result = []
    for start in range(n):
        stack = [start]
        count = 0
        while stack:
            node = stack.pop()
            if seen[node]:
                continue
            seen[node] = True
            count += 1
            stack.extend(adj[node])
        result.append(count)
    return result
