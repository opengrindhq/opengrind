def count_strong_components(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: counts how many times a plain walk along the edges must start afresh.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
    seen = [False] * n
    restarts = 0
    for start in range(n):
        if seen[start]:
            continue
        restarts += 1
        seen[start] = True
        stack = [start]
        while stack:
            v = stack.pop()
            for to in adj[v]:
                if not seen[to]:
                    seen[to] = True
                    stack.append(to)
    return restarts
