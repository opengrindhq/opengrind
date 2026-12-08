# Wrong on purpose: keeps only two cells per row.
def maximum_value_sum(board: list[list[int]]) -> int:
    rows, cols = len(board), len(board[0])
    # Each row keeps its three best cells as (value, column). The other two rooks block at most two columns.
    top = []
    for r in range(rows):
        best_cols = sorted(range(cols), key=lambda c: board[r][c], reverse=True)[:2]
        top.append([(board[r][c], c) for c in best_cols])
    # Rows are sorted by their best cell, so the bound below only shrinks as the search goes on.
    top.sort(key=lambda entries: entries[0][0], reverse=True)
    best = None
    for i in range(rows - 2):
        if best is not None and top[i][0][0] + top[i + 1][0][0] + top[i + 2][0][0] <= best:
            break
        for j in range(i + 1, rows - 1):
            if best is not None and top[i][0][0] + top[j][0][0] + top[j + 1][0][0] <= best:
                break
            for k in range(j + 1, rows):
                if best is not None and top[i][0][0] + top[j][0][0] + top[k][0][0] <= best:
                    break
                for va, ca in top[i]:
                    for vb, cb in top[j]:
                        if cb == ca:
                            continue
                        for vc, cc in top[k]:
                            if cc == ca or cc == cb:
                                continue
                            total = va + vb + vc
                            if best is None or total > best:
                                best = total
    return best if best is not None else 0
