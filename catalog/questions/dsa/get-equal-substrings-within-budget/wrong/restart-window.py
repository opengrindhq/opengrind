def equal_substring(s: str, t: str, max_cost: int) -> int:
    # Wrong on purpose: when the budget is exceeded, the window restarts just after the letter that broke it.
    left = 0
    total = 0
    best = 0
    for right in range(len(s)):
        cost = abs(ord(s[right]) - ord(t[right]))
        total += cost
        if total > max_cost:
            left = right + 1
            total = 0
        length = right - left + 1
        best = max(best, length)
    return best
