def max_diff(s: str) -> int:
    n = len(s)
    best = -n  # the lowest score a substring can have
    for start in range(n):
        score = 0
        for end in range(start, n):
            worth = 1 if s[end] == '0' else -1
            score += worth  # the substring from start to end
            best = max(best, score)
    return best
