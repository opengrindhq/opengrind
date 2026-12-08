def min_flips(s: str) -> int:
    n = len(s)
    # Positions use the parity of the index in the doubled string, so the window is compared
    # with both alternating strings at once: the count and n minus the count.
    count = 0
    best = n
    for k in range(2 * n):
        if s[k % n] != str(k % 2):
            count += 1
        if k >= n and s[k - n] != str((k - n) % 2):
            count -= 1
        if k >= n - 1:
            best = min(best, count, n - count)
    return best
