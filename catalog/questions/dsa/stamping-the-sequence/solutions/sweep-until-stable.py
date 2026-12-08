def moves_to_stamp(stamp: str, target: str) -> list[int]:
    m, n = len(stamp), len(target)
    board = list(target)
    undone = []
    changed = True
    while changed:
        changed = False
        for s in range(n - m + 1):
            window = board[s:s + m]
            fits = all(c == "?" or c == stamp[j] for j, c in enumerate(window))
            if fits and any(c != "?" for c in window):
                undone.append(s)
                board[s:s + m] = ["?"] * m
                changed = True
    if any(c != "?" for c in board):
        return []
    return undone[::-1]
