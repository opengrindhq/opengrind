def transpose(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: assumes the grid is square, so one count serves for both sides.
    n = len(matrix)
    return [[matrix[j][i] for j in range(n)] for i in range(n)]
