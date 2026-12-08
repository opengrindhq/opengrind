def max_power(s: str) -> int:
    best = 1
    run = 1
    for i in range(1, len(s)):
        # A matching letter extends the stretch; a new letter starts a fresh stretch of one.
        run = run + 1 if s[i] == s[i - 1] else 1
        best = max(best, run)
    return best
