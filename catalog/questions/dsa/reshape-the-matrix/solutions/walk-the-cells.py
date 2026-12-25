def matrix_reshape(mat: list[list[int]], r: int, c: int) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    if m * n != r * c:
        return mat
    result = [[0] * c for _ in range(r)]
    for index in range(m * n):
        i, j = index // n, index % n
        row, col = index // c, index % c
        value = mat[i][j]
        result[row][col] = value
    return result
