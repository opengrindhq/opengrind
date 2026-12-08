def min_taps(n, ranges):
    # Wrong on purpose: always open the tap at the furthest point watered so far, even if a tap further back reaches more.
    covered = 0
    taps = 0
    while covered < n:
        reach = min(n, covered + ranges[covered])
        if reach <= covered:
            return -1
        covered = reach
        taps += 1
    return taps
