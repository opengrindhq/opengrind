def maximum_value_sum(board):
    m, n = len(board), len(board[0])
    cells = [(r, c) for r in range(m) for c in range(n)]
    best = None
    for a in range(len(cells)):
        ra, ca = cells[a]
        for b in range(a + 1, len(cells)):
            rb, cb = cells[b]
            if rb == ra or cb == ca:
                continue
            for c in range(b + 1, len(cells)):
                rc, cc = cells[c]
                if rc in (ra, rb) or cc in (ca, cb):
                    continue
                total = board[ra][ca] + board[rb][cb] + board[rc][cc]
                if best is None or total > best:
                    best = total
    return best
