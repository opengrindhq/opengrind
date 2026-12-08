def maximum_value_sum(board: list[list[int]]) -> int:
    # Wrong on purpose: take the largest free cell three times, blocking its row and column each time.
    rows, cols = len(board), len(board[0])
    used_rows, used_cols = set(), set()
    total = 0
    for _ in range(3):
        best = None
        for r in range(rows):
            if r in used_rows:
                continue
            for c in range(cols):
                if c in used_cols:
                    continue
                if best is None or board[r][c] > best[0]:
                    best = (board[r][c], r, c)
        value, r, c = best
        total += value
        used_rows.add(r)
        used_cols.add(c)
    return total
