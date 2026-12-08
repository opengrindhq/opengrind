def min_cut(s: str) -> int:
    def pieces(start):
        # Fewest pieces that cover s[start:], trying every palindrome that could come first.
        if start == len(s):
            return 0
        best = len(s)
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece == piece[::-1]:
                best = min(best, 1 + pieces(end))
        return best

    return pieces(0) - 1
