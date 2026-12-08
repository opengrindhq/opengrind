def longest_continuous_substring(s: str) -> int:
    # Wrong on purpose: counts any rise in the letters, not only a rise of exactly one step.
    best = 0
    run = 0
    for i, letter in enumerate(s):
        if i > 0 and letter > s[i - 1]:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
