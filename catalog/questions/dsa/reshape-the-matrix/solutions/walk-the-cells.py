def matrix_reshape(mat: list[list[int]], r: int, c: int) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    if m * n != r * c:
        return mat
    result = [[0] * c for _ in range(r)]
    for index in range(m * n):
        result[index // c][index % c] = mat[index // n][index % n]
    return result
