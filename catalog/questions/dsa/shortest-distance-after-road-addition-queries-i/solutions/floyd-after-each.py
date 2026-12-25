def shortest_distance_after_queries(n: int, queries: list[list[int]]) -> list[int]:
    # After each query, recompute the distance between every pair of cities from scratch.
    unreachable = float("inf")
    roads = [[False] * n for _ in range(n)]
    for i in range(n - 1):
        roads[i][i + 1] = True
    answer = []
    for u, v in queries:
        roads[u][v] = True
        dist = [[0 if a == b else (1 if roads[a][b] else unreachable) for b in range(n)] for a in range(n)]
        for middle in range(n):
            for a in range(n):
                for b in range(n):
                    if dist[a][middle] + dist[middle][b] < dist[a][b]:
                        dist[a][b] = dist[a][middle] + dist[middle][b]
        answer.append(dist[0][n - 1])
    return answer
