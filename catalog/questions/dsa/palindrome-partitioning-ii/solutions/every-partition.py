def min_cut(s: str) -> int:
    n = len(s)

    def pieces(start):
        # Fewest palindromes that s[start:] can be cut into, trying every one that could come first.
        if start == n:
            return 0
        best = n
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if piece == piece[::-1]:
                rest = pieces(end)
                count = 1 + rest
                best = min(best, count)
        return best

    cuts = pieces(0) - 1  # a cut falls between two pieces, so there is one fewer
    return cuts
