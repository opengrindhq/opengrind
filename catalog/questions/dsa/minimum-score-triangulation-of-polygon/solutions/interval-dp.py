def min_score_triangulation(values: list[int]) -> int:
    n = len(values)
    # best[i][j]: the lowest score for cutting the piece with corners i to j.
    best = [[0] * n for _ in range(n)]
    for length in range(2, n):
        for i in range(n - length):
            j = i + length
            best[i][j] = min(best[i][k] + best[k][j] + values[i] * values[k] * values[j] for k in range(i + 1, j))
    return best[0][n - 1]
