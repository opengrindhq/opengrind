def maximum_value_sum(board):
    # Wrong on purpose: take the biggest cell, cross out its row and column, and repeat.
    rows = set(range(len(board)))
    cols = set(range(len(board[0])))
    total = 0
    for _ in range(3):
        best = None
        for r in sorted(rows):
            for c in sorted(cols):
                if best is None or board[r][c] > board[best[0]][best[1]]:
                    best = (r, c)
        total += board[best[0]][best[1]]
        rows.discard(best[0])
        cols.discard(best[1])
    return total
