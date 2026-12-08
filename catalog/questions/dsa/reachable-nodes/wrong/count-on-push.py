def reachable_counts(n: int, sources: list[int], targets: list[int]) -> list[int]:
    # Wrong on purpose: a node is counted when it is first pushed, but only marked seen when popped,
    # so a node reached along two paths before it is popped is counted once per path.
    adj = [[] for _ in range(n)]
    for u, v in zip(sources, targets):
        adj[u].append(v)
    result = []
    for start in range(n):
        seen = [False] * n
        stack = [start]
        count = 1
        while stack:
            node = stack.pop()
            if seen[node]:
                continue
            seen[node] = True
            for nxt in adj[node]:
                if not seen[nxt]:
                    count += 1
                    stack.append(nxt)
        result.append(count)
    return result
