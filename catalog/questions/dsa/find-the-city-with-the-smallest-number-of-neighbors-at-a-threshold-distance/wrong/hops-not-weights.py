def find_the_city(n: int, edges: list[list[int]], distance_threshold: int) -> int:
    # Wrong on purpose: every road counts as one step, whatever its length.
    INF = float("inf")
    dist = [[INF] * n for _ in range(n)]
    for i in range(n):
        dist[i][i] = 0
    for a, b, _ in edges:
        dist[a][b] = 1
        dist[b][a] = 1
    for k in range(n):
        for i in range(n):
            for j in range(n):
                if dist[i][k] + dist[k][j] < dist[i][j]:
                    dist[i][j] = dist[i][k] + dist[k][j]
    best_city, best_count = -1, INF
    for i in range(n):
        count = sum(1 for j in range(n) if j != i and dist[i][j] <= distance_threshold)
        if count <= best_count:
            best_city, best_count = i, count
    return best_city
