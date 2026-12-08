def is_match(s: str, p: str) -> bool:
    # Wrong on purpose: once the pattern is used up, the text left over is ignored.
    def go(i: int, j: int) -> bool:
        if j == len(p):
            return True
        first = i < len(s) and p[j] in (s[i], '.')
        if j + 1 < len(p) and p[j + 1] == '*':
            return go(i, j + 2) or (first and go(i + 1, j))
        return first and go(i + 1, j + 1)
    return go(0, 0)
