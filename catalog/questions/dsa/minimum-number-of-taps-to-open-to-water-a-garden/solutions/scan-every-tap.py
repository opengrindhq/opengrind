def min_taps(n, ranges):
    covered = 0
    taps = 0
    while covered < n:
        # Look at every tap whose stretch starts inside the watered part, and take the one with the furthest end.
        best = covered
        tap = -1
        for j, r in enumerate(ranges):
            if j - r <= covered and j + r > best:
                best = j + r
                tap = j
        if tap == -1:
            return -1
        # Open that tap.
        covered = min(best, n)
        taps += 1
    return taps
