def max_increasing_cells(mat: list[list[int]]) -> int:
    rows, cols = len(mat), len(mat[0])
    cells = sorted(((mat[r][c], r, c) for r in range(rows) for c in range(cols)), reverse=True)
    row_best = [0] * rows  # longest chain starting at a finished cell in each row
    col_best = [0] * cols  # longest chain starting at a finished cell in each column
    answer = 0
    i = 0
    while i < len(cells):
        j = i
        while j < len(cells) and cells[j][0] == cells[i][0]:
            j += 1
        # Equal values can't jump to each other, so the whole group is computed before any best is updated.
        group = []
        for _, r, c in cells[i:j]:
            best_next = max(row_best[r], col_best[c])
            length = 1 + best_next
            group.append((r, c, length))
            answer = max(answer, length)
        for r, c, found in group:
            row_best[r] = max(row_best[r], found)
            col_best[c] = max(col_best[c], found)
        i = j
    return answer
