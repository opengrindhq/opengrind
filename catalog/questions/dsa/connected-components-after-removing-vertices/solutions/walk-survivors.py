def components_after_removal(n: int, edges: list[list[int]], invaders: list[int]) -> list[list[int]]:
    gone = set(invaders)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        if u not in gone and v not in gone:
            adj[u].append(v)
            adj[v].append(u)
    seen = [False] * n
    result = []
    for start in range(n):
        if start in gone or seen[start]:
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
        result.append(sorted(group))
    return result
