def maximum_length(s: str) -> int:
    n = len(s)
    best = -1
    counted = set()
    for i in range(n):
        for j in range(i + 1, n + 1):
            piece = s[i:j]
            size = len(piece)
            if len(set(piece)) != 1 or piece in counted:
                continue
            counted.add(piece)
            # Count every place the piece starts, overlaps included: one copy each.
            copies = sum(1 for p in range(n - size + 1) if s[p:p + size] == piece)
            if copies >= 3:
                best = max(best, size)
    return best
