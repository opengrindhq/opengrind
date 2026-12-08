def maximum_length(s: str) -> int:
    n = len(s)
    best = -1
    counted = set()
    for i in range(n):
        for j in range(i + 1, n + 1):
            piece = s[i:j]
            if len(set(piece)) != 1 or piece in counted:
                continue
            counted.add(piece)
            # Count every starting place, overlapping ones included.
            occurrences = sum(1 for p in range(n - len(piece) + 1) if s[p:p + len(piece)] == piece)
            if occurrences >= 3:
                best = max(best, len(piece))
    return best
