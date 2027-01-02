def max_difference(mat: list[list[int]]) -> int:
    # Wrong on purpose: the table starts at the cell itself, so a pair can share a row, a column, or be the same cell.
    n = len(mat)
    NEG = -10**9
    best = [[NEG] * (n + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(n - 1, -1, -1):
            best[i][j] = max(mat[i][j], best[i + 1][j], best[i][j + 1])
    ans = NEG
    for c in range(n):
        for d in range(n):
            partner = best[c][d]
            diff = partner - mat[c][d]
            ans = max(ans, diff)
    return ans
