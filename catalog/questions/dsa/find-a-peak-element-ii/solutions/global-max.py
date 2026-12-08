def find_peak_grid(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    best_r, best_c = 0, 0
    for r in range(m):
        for c in range(n):
            if mat[r][c] > mat[best_r][best_c]:
                best_r, best_c = r, c
    return [best_r, best_c]
