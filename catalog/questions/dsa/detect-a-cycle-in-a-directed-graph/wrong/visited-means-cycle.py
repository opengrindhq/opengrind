def has_cycle(adj: list[list[int]]) -> bool:
    n = len(adj)
    seen = [False] * n
    for start in range(n):
        if seen[start]:
            continue
        seen[start] = True
        stack = [start]
        while stack:
            u = stack.pop()
            for v in adj[u]:
                if seen[v]:
                    return True
                seen[v] = True
                stack.append(v)
    return False
