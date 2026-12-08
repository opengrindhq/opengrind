def min_taps(n, ranges):
    # Wrong on purpose: open taps in order of their furthest end, ignoring whether they start inside the watered part.
    by_reach = sorted(((j + r, j - r) for j, r in enumerate(ranges)), reverse=True)
    covered = 0
    taps = 0
    for end, _start in by_reach:
        if covered >= n or end <= covered:
            break
        covered = min(n, end)
        taps += 1
    return taps if covered >= n else -1
