def find_diagonal_order(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    out = []
    for d in range(m + n - 1):
        # Diagonal d holds the cells with row + column = d that lie inside the matrix.
        top = max(0, d - (n - 1))
        bottom = min(m - 1, d)
        if d % 2 == 1:  # odd: from the top-right end down to the bottom-left end
            rows = range(top, bottom + 1)
        else:  # even: from the bottom-left end up to the top-right end
            rows = range(bottom, top - 1, -1)
        for r in rows:
            out.append(mat[r][d - r])
    return out
