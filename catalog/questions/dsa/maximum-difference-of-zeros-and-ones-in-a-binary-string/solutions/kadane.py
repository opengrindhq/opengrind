def max_diff(s: str) -> int:
    best = cur = 1 if s[0] == '0' else -1
    for ch in s[1:]:
        step = 1 if ch == '0' else -1
        cur = max(step, cur + step)
        best = max(best, cur)
    return best
