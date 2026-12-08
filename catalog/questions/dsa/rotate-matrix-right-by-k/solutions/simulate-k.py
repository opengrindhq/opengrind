def rotate_matrix_right(mat: list[list[int]], k: int) -> list[list[int]]:
    rows = [list(row) for row in mat]
    for _ in range(k):
        rows = [[row[-1]] + row[:-1] for row in rows]
    return rows
