def last_substring(s: str) -> str:
    n = len(s)
    best = ""
    for start in range(n):
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if piece > best:
                best = piece
    return best
