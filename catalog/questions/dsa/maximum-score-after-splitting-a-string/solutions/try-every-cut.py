def max_score(s: str) -> int:
    best = 0
    for k in range(1, len(s)):
        left, right = s[:k], s[k:]
        best = max(best, left.count("0") + right.count("1"))
    return best
