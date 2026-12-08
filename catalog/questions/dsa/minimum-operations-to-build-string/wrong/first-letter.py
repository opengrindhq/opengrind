def min_operations(s: str) -> int:
    # Wrong on purpose: a doubling is allowed when the first letter matches the middle letter.
    n = len(s)
    best = [0] * (n + 1)
    for length in range(1, n + 1):
        best[length] = best[length - 1] + 1
        if length % 2 == 0 and s[0] == s[length // 2]:
            best[length] = min(best[length], best[length // 2] + 1)
    return best[n]
