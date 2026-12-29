def road_table(n: int, roads: list[list[int]], INF: float) -> list[list[float]]:
    # The shortest road between each pair, both ways: 0 to itself, INF where no road joins them.
    base = [[INF] * n for _ in range(n)]
    for i in range(n):
        base[i][i] = 0
    for u, v, w in roads:
        if w < base[u][v]:
            base[u][v] = w
            base[v][u] = w
    return base


def number_of_sets(n: int, max_distance: int, roads: list[list[int]]) -> int:
    INF = float("inf")
    base = road_table(n, roads, INF)
    count = 0
    for keep in range(1 << n):
        # Bit i of keep is set when branch i stays open.
        nodes = [i for i in range(n) if keep >> i & 1]
        dist = [row[:] for row in base]
        # Let each open branch in turn be a stop, and keep any shorter way it gives.
        for k in nodes:
            for i in nodes:
                for j in nodes:
                    if dist[i][k] + dist[k][j] < dist[i][j]:
                        dist[i][j] = through = dist[i][k] + dist[k][j]
        farthest = max((dist[i][j] for i in nodes for j in nodes), default=0)
        if farthest <= max_distance:
            count += 1
    return count
