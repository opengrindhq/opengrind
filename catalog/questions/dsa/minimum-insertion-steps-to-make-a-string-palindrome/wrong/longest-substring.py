def min_insertions(s: str) -> int:
    # Wrong on purpose: the longest palindrome that is a run of neighbouring letters.
    n = len(s)
    best = 1
    for i in range(n):
        for j in range(i, n):
            piece = s[i:j + 1]
            if piece == piece[::-1]:
                best = max(best, len(piece))
    return n - best
