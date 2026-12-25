def max_power(s: str) -> int:
    # Wrong on purpose: a new stretch starts at zero, not one, so its first letter is never counted.
    best = 1
    run = 1
    for i in range(1, len(s)):
        if s[i] == s[i - 1]:
            run += 1
        else:
            run = 0
        best = max(best, run)
    return best
