def number_of_sets(n: int, max_distance: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: distances are measured once on the whole map, so a route through a closed branch still counts.
    INF = float("inf")
    dist = [[INF] * n for _ in range(n)]
    for i in range(n):
        dist[i][i] = 0
    for u, v, w in roads:
        dist[u][v] = min(dist[u][v], w)
        dist[v][u] = dist[u][v]
    for k in range(n):
        for i in range(n):
            for j in range(n):
                dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j])
    count = 0
    for keep in range(1 << n):
        nodes = [i for i in range(n) if keep >> i & 1]
        if all(dist[i][j] <= max_distance for i in nodes for j in nodes):
            count += 1
    return count
