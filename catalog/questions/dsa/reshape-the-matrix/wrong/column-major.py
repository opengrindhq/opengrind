def matrix_reshape(mat: list[list[int]], r: int, c: int) -> list[list[int]]:
    # Wrong on purpose: reads the cells down each column instead of across each row.
    m, n = len(mat), len(mat[0])
    if m * n != r * c:
        return mat
    cells = [mat[i][j] for j in range(n) for i in range(m)]
    return [cells[i * c:(i + 1) * c] for i in range(r)]
