def road_lengths(n: int, edges: list[list[int]], INF: float) -> list[list[int]]:
    # The table before any stops: 0 to itself, a road's length both ways, INF for the rest.
    table = [[INF] * n for _ in range(n)]
    for i in range(n):
        table[i][i] = 0
    for a, b, w in edges:
        table[a][b] = table[b][a] = w
    return table


def find_the_city(n: int, edges: list[list[int]], distance_threshold: int) -> int:
    INF = float("inf")
    dist = road_lengths(n, edges, INF)
    # Let each city in turn be a stop, and keep any shorter trip it gives.
    for k in range(n):
        for i in range(n):
            if dist[i][k] == INF:
                continue
            for j in range(n):
                through = dist[i][k] + dist[k][j]
                if through < dist[i][j]:
                    dist[i][j] = through
    best_city, best_count = -1, n
    for i in range(n):
        close = [j for j in range(n) if j != i and dist[i][j] <= distance_threshold]
        count = len(close)
        if count <= best_count:
            best_city, best_count = i, count
    return best_city
