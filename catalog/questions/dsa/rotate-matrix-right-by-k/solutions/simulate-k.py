def rotate_matrix_right(mat: list[list[int]], k: int) -> list[list[int]]:
    rows = mat
    for rotation in range(1, k + 1):
        moved = [[row[-1]] + row[:-1] for row in rows]
        rows = moved
    return rows
