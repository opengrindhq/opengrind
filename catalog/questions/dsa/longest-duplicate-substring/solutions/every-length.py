def longest_dup_substring(s):
    n = len(s)
    for length in range(n - 1, 0, -1):
        seen = set()
        for start in range(n - length + 1):
            piece = s[start:start + length]
            if piece in seen:
                return piece
            seen.add(piece)
    return ""
