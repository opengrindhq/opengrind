def can_make_arithmetic_progression(arr):
    # Wrong on purpose: only checks that the two ends are the right distance apart.
    ordered = sorted(arr)
    gap = ordered[1] - ordered[0]
    return ordered[-1] - ordered[0] == gap * (len(ordered) - 1)
