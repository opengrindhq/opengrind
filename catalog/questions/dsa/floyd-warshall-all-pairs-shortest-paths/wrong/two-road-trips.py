def all_pairs_distances(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: only the direct road and trips of exactly two roads are compared.
    INF = 10**9
    n = len(matrix)
    direct = [[0 if i == j else (INF if matrix[i][j] == -1 else matrix[i][j]) for j in range(n)] for i in range(n)]
    result = [row[:] for row in direct]
    for i in range(n):
        for j in range(n):
            for k in range(n):
                result[i][j] = min(result[i][j], direct[i][k] + direct[k][j])
    return [[-1 if d >= INF else d for d in row] for row in result]
