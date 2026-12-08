def shortest_route(n, edges):
    best = [None] * (n + 1)
    came_from = [0] * (n + 1)
    best[1] = 0
    for _ in range(n - 1):
        for a, b, w in edges:
            for u, v in ((a, b), (b, a)):
                if best[u] is not None and (best[v] is None or best[u] + w < best[v]):
                    best[v] = best[u] + w
                    came_from[v] = u
    if best[n] is None:
        return [-1]
    route = [n]
    while route[-1] != 1:
        route.append(came_from[route[-1]])
    route.reverse()
    return [best[n]] + route
