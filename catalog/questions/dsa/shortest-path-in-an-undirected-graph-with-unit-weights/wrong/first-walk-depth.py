def shortest_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: records the depth at which a stack-driven walk first reaches each vertex.
    adjacent = [[] for _ in range(n)]
    for u, v in edges:
        adjacent[u].append(v)
        adjacent[v].append(u)
    dist = [-1] * n
    stack = [(0, 0)]
    while stack:
        node, depth = stack.pop()
        if dist[node] == -1:
            dist[node] = depth
            for nxt in adjacent[node]:
                if dist[nxt] == -1:
                    stack.append((nxt, depth + 1))
    return dist
