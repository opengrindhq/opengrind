def equal_substring(s: str, t: str, max_cost: int) -> int:
    # Wrong on purpose: when the budget is exceeded, the window restarts just after the letter that broke it.
    left = 0
    total = 0
    best = 0
    for right in range(len(s)):
        total += abs(ord(s[right]) - ord(t[right]))
        if total > max_cost:
            left = right + 1
            total = 0
        best = max(best, right - left + 1)
    return best
