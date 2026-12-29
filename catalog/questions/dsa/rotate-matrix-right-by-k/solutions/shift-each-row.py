def rotate_matrix_right(mat: list[list[int]], k: int) -> list[list[int]]:
    n, m = len(mat), len(mat[0])
    s = k % m
    out = [[None] * m for _ in range(n)]
    for j in range(m):
        target = j + s
        place = target % m
        for i in range(n):
            out[i][place] = mat[i][j]
    return out
