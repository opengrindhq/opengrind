def max_increasing_cells(mat: list[list[int]]) -> int:
    rows, cols = len(mat), len(mat[0])
    cells = sorted(((mat[r][c], r, c) for r in range(rows) for c in range(cols)), reverse=True)
    row_best = [0] * rows  # longest chain ending at a finished cell in each row
    col_best = [0] * cols  # longest chain ending at a finished cell in each column
    answer = 0
    i = 0
    while i < len(cells):
        j = i
        while j < len(cells) and cells[j][0] == cells[i][0]:
            j += 1
        # Equal values can't be chained, so the whole group is computed before any best is updated.
        group = []
        for _, r, c in cells[i:j]:
            length = 1 + max(row_best[r], col_best[c])
            group.append((r, c, length))
            answer = max(answer, length)
        for r, c, length in group:
            row_best[r] = max(row_best[r], length)
            col_best[c] = max(col_best[c], length)
        i = j
    return answer
