def max_two_digit(s: str) -> int:
    best = 0
    for i in range(len(s) - 1):
        best = max(best, int(s[i]) * 10 + int(s[i + 1]))
    return best
