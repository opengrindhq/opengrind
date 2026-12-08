def max_diff(s: str) -> int:
    best = -len(s)
    for i in range(len(s)):
        total = 0
        for j in range(i, len(s)):
            total += 1 if s[j] == '0' else -1
            best = max(best, total)
    return best
