def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    INF = 10**9

    def one_pass(cost: list[int]) -> bool:
        changed = False
        for u, v, w in edges:
            if cost[u] != INF and cost[u] + w < cost[v]:
                cost[v] = cost[u] + w
                changed = True
        return changed

    # Starting every city at 0 is like a free route into each one. If costs still fall in
    # pass number vertex_count, some loop of routes is negative.
    probe = [0] * vertex_count
    negative_loop = True
    for _ in range(vertex_count):
        if not one_pass(probe):
            negative_loop = False
            break
    if negative_loop:
        return [-1]

    dist = [INF] * vertex_count
    dist[source] = 0
    for _ in range(vertex_count - 1):
        if not one_pass(dist):
            break
    return dist
