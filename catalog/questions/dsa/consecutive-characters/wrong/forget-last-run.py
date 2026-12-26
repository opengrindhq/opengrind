def max_power(s: str) -> int:
    # Wrong on purpose: a stretch is compared only when a different letter comes, so the last one is never compared.
    best = 0
    run = 1
    for i in range(1, len(s)):
        if s[i] == s[i - 1]:
            run += 1
        else:
            best = max(best, run)
            run = 1
    return best
