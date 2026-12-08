def maximum_value_sum(board: list[list[int]]) -> int:
    cells = [(r, c) for r in range(len(board)) for c in range(len(board[0]))]
    best = None
    for a in range(len(cells)):
        for b in range(a + 1, len(cells)):
            for c in range(b + 1, len(cells)):
                picked = [cells[a], cells[b], cells[c]]
                if len({r for r, _ in picked}) < 3 or len({col for _, col in picked}) < 3:
                    continue
                total = sum(board[r][col] for r, col in picked)
                if best is None or total > best:
                    best = total
    return best
