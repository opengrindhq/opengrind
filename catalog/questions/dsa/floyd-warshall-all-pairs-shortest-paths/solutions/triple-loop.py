def all_pairs_distances(matrix: list[list[int]]) -> list[list[int]]:
    INF = float("inf")
    n = len(matrix)
    dist = [[0 if i == j else (INF if matrix[i][j] == -1 else matrix[i][j]) for j in range(n)] for i in range(n)]
    # Let each town take a turn as a stop; after its turn, every entry is the best trip using only the towns so far as stops.
    for k in range(n):
        for i in range(n):
            if dist[i][k] == INF:
                continue
            for j in range(n):
                through = dist[i][k] + dist[k][j]
                if through < dist[i][j]:
                    dist[i][j] = through
    return [[-1 if d == INF else d for d in row] for row in dist]
