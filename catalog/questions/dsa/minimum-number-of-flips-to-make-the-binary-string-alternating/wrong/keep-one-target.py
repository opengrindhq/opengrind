def min_flips(s: str) -> int:
    # Wrong on purpose: each window is compared only with the pattern that has 0 at even positions.
    n = len(s)
    count = 0
    best = n
    for k in range(2 * n):
        if s[k % n] != str(k % 2):
            count += 1
        if k >= n and s[k - n] != str((k - n) % 2):
            count -= 1
        if k >= n - 1:
            best = min(best, count)
    return best
