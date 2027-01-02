def max_diff(s: str) -> int:
    # Wrong on purpose: the total never lets go of the front of the string, so only prefixes are scored.
    best = -len(s)
    total = 0
    for ch in s:
        total += 1 if ch == '0' else -1
        best = max(best, total)
    return best
