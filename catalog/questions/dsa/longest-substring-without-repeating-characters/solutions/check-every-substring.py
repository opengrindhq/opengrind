def length_of_longest_substring(s: str) -> int:
    best = 0
    n = len(s)
    for start in range(n):
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if len(set(piece)) == len(piece):
                best = max(best, len(piece))
    return best
