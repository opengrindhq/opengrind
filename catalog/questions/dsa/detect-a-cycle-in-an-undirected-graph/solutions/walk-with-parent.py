def has_cycle(adj: list[list[int]]) -> bool:
    n = len(adj)
    seen = [False] * n
    parent = [-1] * n
    for start in range(n):
        if seen[start]:
            continue
        seen[start] = True
        stack = [start]
        while stack:
            u = stack.pop()
            for v in adj[u]:
                if not seen[v]:
                    seen[v] = True
                    parent[v] = u
                    stack.append(v)
                elif v != parent[u]:
                    return True
    return False
