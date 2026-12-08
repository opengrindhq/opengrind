def is_boomerang(points):
    # Wrong on purpose: only checks that the three points are different, never whether they line up.
    return len({tuple(p) for p in points}) == 3
