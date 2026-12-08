def number_of_sets(n: int, max_distance: int, roads: list[list[int]]) -> int:
    INF = float("inf")
    base = [[INF] * n for _ in range(n)]
    for i in range(n):
        base[i][i] = 0
    for u, v, w in roads:
        if w < base[u][v]:
            base[u][v] = w
            base[v][u] = w
    count = 0
    for keep in range(1 << n):
        # Bit i of keep is set when branch i stays open.
        nodes = [i for i in range(n) if keep >> i & 1]
        dist = [row[:] for row in base]
        for k in nodes:
            for i in nodes:
                for j in nodes:
                    if dist[i][k] + dist[k][j] < dist[i][j]:
                        dist[i][j] = dist[i][k] + dist[k][j]
        if all(dist[i][j] <= max_distance for i in nodes for j in nodes):
            count += 1
    return count
