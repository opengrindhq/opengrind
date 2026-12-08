def transpose(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: builds only as many rows as the smaller side of the grid.
    m, n = len(matrix), len(matrix[0])
    return [[matrix[j][i] for j in range(m)] for i in range(min(m, n))]
