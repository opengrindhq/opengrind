def find_diagonal_order(mat: list[list[int]]) -> list[int]:
    # Wrong on purpose: bounds the rows by the number of columns, so a matrix with more rows than columns loses its last rows.
    m, n = len(mat), len(mat[0])
    out = []
    for d in range(m + n - 1):
        top = max(0, d - (n - 1))
        bottom = min(n - 1, d)
        rows = range(top, bottom + 1) if d % 2 == 1 else range(bottom, top - 1, -1)
        for r in rows:
            c = d - r
            if 0 <= r < m and 0 <= c < n:
                out.append(mat[r][c])
    return out
