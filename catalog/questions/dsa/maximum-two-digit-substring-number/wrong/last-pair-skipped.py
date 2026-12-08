def max_two_digit(s: str) -> int:
    # Wrong on purpose: stops one pair early, so the last two digits are never read.
    best = 0
    for i in range(len(s) - 2):
        best = max(best, int(s[i]) * 10 + int(s[i + 1]))
    return best
