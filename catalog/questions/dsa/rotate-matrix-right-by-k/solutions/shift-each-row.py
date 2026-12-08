def rotate_matrix_right(mat: list[list[int]], k: int) -> list[list[int]]:
    m = len(mat[0])
    s = k % m
    return [row[m - s:] + row[:m - s] for row in mat]
