def can_change(start: str, target: str) -> bool:
    n = len(target)
    # The cells of start that hold a piece, from left to right.
    starts = [idx for idx, ch in enumerate(start) if ch != "_"]
    for k, i in enumerate(starts):
        # Scan target from the front for the piece with the same number.
        seen = -1
        j = -1
        for idx in range(n):
            if target[idx] != "_":
                seen += 1
                if seen == k:
                    j = idx
                    break
        piece = start[i]
        if j == -1 or piece != target[j]:
            return False
        # An L can only move left and an R can only move right.
        if piece == "L" and i < j:
            return False
        if piece == "R" and i > j:
            return False
    pieces = 0
    for ch in target:
        if ch != "_":
            pieces += 1
    return pieces == len(starts)
