def max_xs_after_flip(s: str) -> int:
    total = s.count('X')
    best = None
    cur = 0
    for ch in s:
        v = 1 if ch == 'Y' else -1
        cur = max(cur + v, v)
        best = cur if best is None else max(best, cur)
    return total + best
