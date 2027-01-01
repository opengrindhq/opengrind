def count_occurrences(parent: str, sub: str) -> int:
    p = parent.lower()
    s = sub.lower()
    m = len(s)
    last = len(p) - m  # the last start that leaves room for s
    count = 0
    for start in range(last + 1):
        piece = p[start:start + m]
        if piece == s:
            count += 1
    return count
