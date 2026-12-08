def reachable_counts(n: int, sources: list[int], targets: list[int]) -> list[int]:
    # Wrong on purpose: each edge replaces the earlier edge from the same node instead of being added to it.
    adj = [[] for _ in range(n)]
    for u, v in zip(sources, targets):
        adj[u] = [v]
    result = []
    for start in range(n):
        seen = [False] * n
        seen[start] = True
        stack = [start]
        count = 0
        while stack:
            node = stack.pop()
            count += 1
            for nxt in adj[node]:
                if not seen[nxt]:
                    seen[nxt] = True
                    stack.append(nxt)
        result.append(count)
    return result
