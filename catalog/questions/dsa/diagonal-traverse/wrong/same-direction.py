def find_diagonal_order(mat: list[list[int]]) -> list[int]:
    # Wrong on purpose: every diagonal is walked the same way, so the alternation is lost.
    m, n = len(mat), len(mat[0])
    out = []
    for d in range(m + n - 1):
        top = max(0, d - (n - 1))
        bottom = min(m - 1, d)
        for r in range(top, bottom + 1):
            out.append(mat[r][d - r])
    return out
