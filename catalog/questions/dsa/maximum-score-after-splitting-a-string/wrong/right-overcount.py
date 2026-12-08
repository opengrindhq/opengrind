def max_score(s: str) -> int:
    # Wrong on purpose: the right part starts one character too early, so the last left character is counted twice.
    best = 0
    for k in range(1, len(s)):
        best = max(best, s[:k].count("0") + s[k - 1:].count("1"))
    return best
