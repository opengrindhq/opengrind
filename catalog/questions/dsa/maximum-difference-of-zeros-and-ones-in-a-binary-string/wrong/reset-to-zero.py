def max_diff(s: str) -> int:
    # Wrong on purpose: the running total is floored at zero, so an all-ones string gives 0.
    best = cur = 0
    for ch in s:
        step = 1 if ch == '0' else -1
        cur = max(0, cur + step)
        best = max(best, cur)
    return best
