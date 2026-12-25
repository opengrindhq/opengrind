def matrix_reshape(mat: list[list[int]], r: int, c: int) -> list[list[int]]:
    # Wrong on purpose: reads the cells down each column instead of across each row.
    m, n = len(mat), len(mat[0])
    if m * n != r * c:
        return mat
    result = [[0] * c for _ in range(r)]
    index = 0
    for j in range(n):
        for i in range(m):
            result[index // c][index % c] = mat[i][j]
            index += 1
    return result
