def find_peak_grid(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    best_row, best_col = 0, 0
    for r in range(m):
        for c in range(n):
            if mat[r][c] > mat[best_row][best_col]:
                best_row, best_col = r, c
    return [best_row, best_col]
