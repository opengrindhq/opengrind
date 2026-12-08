def equal_substring(s: str, t: str, max_cost: int) -> int:
    # Wrong on purpose: each letter is checked against the budget on its own, never the running total.
    best = 0
    run = 0
    for i in range(len(s)):
        if abs(ord(s[i]) - ord(t[i])) <= max_cost:
            run += 1
            best = max(best, run)
        else:
            run = 0
    return best
