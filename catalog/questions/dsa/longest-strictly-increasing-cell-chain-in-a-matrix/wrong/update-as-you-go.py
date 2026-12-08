def max_increasing_cells(mat: list[list[int]]) -> int:
    # Wrong on purpose: each cell's length is recorded at once, so cells with equal values can chain together.
    rows, cols = len(mat), len(mat[0])
    cells = sorted(((mat[r][c], r, c) for r in range(rows) for c in range(cols)), reverse=True)
    row_best = [0] * rows
    col_best = [0] * cols
    answer = 0
    for _, r, c in cells:
        length = 1 + max(row_best[r], col_best[c])
        row_best[r] = max(row_best[r], length)
        col_best[c] = max(col_best[c], length)
        answer = max(answer, length)
    return answer
