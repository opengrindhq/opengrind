def moves_to_stamp(stamp: str, target: str) -> list[int]:
    m, n = len(stamp), len(target)
    starts = n - m + 1  # how many places the stamp can go
    undone = []
    board = list(target)
    changed = True
    while changed:
        changed = False
        for s in range(starts):
            window = board[s:s + m]
            # A question mark fits any letter of the stamp.
            fits = all(c == "?" or c == stamp[j] for j, c in enumerate(window))
            if fits and any(c != "?" for c in window):
                undone.append(s)
                board[s:s + m] = ["?"] * m
                changed = True
    if any(c != "?" for c in board):
        return []
    return undone[::-1]
