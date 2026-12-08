def all_pairs_distances(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the stop town is the innermost loop, so a pair is read before its stops are final.
    INF = 10**9
    n = len(matrix)
    dist = [[INF] * n for _ in range(n)]
    for i in range(n):
        for j in range(n):
            if i == j:
                dist[i][j] = 0
            elif matrix[i][j] != -1:
                dist[i][j] = matrix[i][j]
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if dist[i][k] != INF and dist[k][j] != INF and dist[i][k] + dist[k][j] < dist[i][j]:
                    dist[i][j] = dist[i][k] + dist[k][j]
    return [[-1 if d == INF else d for d in row] for row in dist]
