def longest_dup_substring(s):
    # Wrong on purpose: a second copy counts only if it starts after the first copy ends.
    n = len(s)
    for length in range(n - 1, 0, -1):
        first = {}
        for start in range(n - length + 1):
            piece = s[start:start + length]
            if piece in first and start - first[piece] >= length:
                return piece
            first.setdefault(piece, start)
    return ""
