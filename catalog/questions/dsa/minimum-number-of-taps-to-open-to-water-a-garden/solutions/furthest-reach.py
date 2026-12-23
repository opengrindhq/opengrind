def min_taps(n, ranges):
    # best[s] is the furthest end, clamped to the garden, of any tap whose stretch starts at s.
    best = [0] * (n + 1)
    for j, r in enumerate(ranges):
        start = max(0, j - r)
        end = min(n, j + r)
        best[start] = max(best[start], end)
    taps = 0
    covered = 0
    far = 0
    i = 0
    while covered < n:
        while i <= covered:
            far = max(far, best[i])
            i += 1
        if far <= covered:
            return -1
        taps += 1
        covered = far
    return taps
