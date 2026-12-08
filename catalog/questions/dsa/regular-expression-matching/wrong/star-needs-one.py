def is_match(s: str, p: str) -> bool:
    # Wrong on purpose: a star is treated as one or more copies, so the zero-copy choice is missing.
    def go(i: int, j: int) -> bool:
        if j == len(p):
            return i == len(s)
        first = i < len(s) and p[j] in (s[i], '.')
        if j + 1 < len(p) and p[j + 1] == '*':
            return first and (go(i + 1, j) or go(i + 1, j + 2))
        return first and go(i + 1, j + 1)
    return go(0, 0)
