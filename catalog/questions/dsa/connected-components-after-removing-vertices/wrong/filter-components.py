def components_after_removal(n: int, edges: list[list[int]], invaders: list[int]) -> list[list[int]]:
    # Wrong on purpose: groups the full graph first, then drops the invaded kingdoms from each group.
    gone = set(invaders)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    seen = [False] * n
    result = []
    for start in range(n):
        if seen[start]:
            continue
        seen[start] = True
        stack = [start]
        group = []
        while stack:
            x = stack.pop()
            group.append(x)
            for y in adj[x]:
                if not seen[y]:
                    seen[y] = True
                    stack.append(y)
        survivors = sorted(x for x in group if x not in gone)
        if survivors:
            result.append(survivors)
    return result
