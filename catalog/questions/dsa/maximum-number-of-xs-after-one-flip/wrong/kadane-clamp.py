def max_xs_after_flip(s: str) -> int:
    # Wrong on purpose: allows flipping nothing, so an all-X string keeps its count.
    total = s.count('X')
    best = cur = 0
    for ch in s:
        v = 1 if ch == 'Y' else -1
        cur = max(cur + v, 0)
        best = max(best, cur)
    return total + best
