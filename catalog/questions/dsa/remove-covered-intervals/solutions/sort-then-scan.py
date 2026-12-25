def remove_covered_intervals(intervals: list[list[int]]) -> int:
    # Equal starts put the longer interval first, so a shorter one behind it is seen as covered.
    order = sorted(intervals, key=lambda x: (x[0], -x[1]))
    kept = 0
    furthest = -1  # no end seen yet
    for start, end in order:
        if end > furthest:
            kept += 1
            furthest = end
    return kept
