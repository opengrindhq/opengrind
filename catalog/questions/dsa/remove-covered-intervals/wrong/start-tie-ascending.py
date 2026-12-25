def remove_covered_intervals(intervals: list[list[int]]) -> int:
    # Wrong on purpose: equal starts are ordered shortest first.
    order = sorted(intervals)
    kept = 0
    furthest = -1
    for start, end in order:
        if end > furthest:
            kept += 1
            furthest = end
    return kept
