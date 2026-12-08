def min_taps(n, ranges):
    covered = 0
    taps = 0
    while covered < n:
        # Look at every tap whose watered stretch starts inside the watered part, and take the furthest end.
        best = covered
        for j, r in enumerate(ranges):
            if j - r <= covered:
                best = max(best, j + r)
        if best == covered:
            return -1
        covered = min(best, n)
        taps += 1
    return taps
