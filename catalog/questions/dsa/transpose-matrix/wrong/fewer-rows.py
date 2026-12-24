def transpose(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: builds only as many rows as the smaller side of the grid.
    m, n = len(matrix), len(matrix[0])
    rows = min(m, n)
    result = [[0] * m for _ in range(rows)]
    for j in range(rows):
        for i in range(m):
            result[j][i] = matrix[i][j]
    return result
