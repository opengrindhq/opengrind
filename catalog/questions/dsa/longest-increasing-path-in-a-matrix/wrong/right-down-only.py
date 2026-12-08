def longest_increasing_path(matrix: list[list[int]]) -> int:
    # Wrong on purpose: only right and down steps are tried, as in a grid that is walked from its top left corner.
    m, n = len(matrix), len(matrix[0])
    best = [[1] * n for _ in range(m)]  # best[i][j]: longest path from (i, j) going right or down
    for i in range(m - 1, -1, -1):
        for j in range(n - 1, -1, -1):
            if j + 1 < n and matrix[i][j + 1] > matrix[i][j]:
                best[i][j] = max(best[i][j], 1 + best[i][j + 1])
            if i + 1 < m and matrix[i + 1][j] > matrix[i][j]:
                best[i][j] = max(best[i][j], 1 + best[i + 1][j])
    return max(max(row) for row in best)
