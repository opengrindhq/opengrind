def remove_covered_intervals(intervals: list[list[int]]) -> int:
    # Wrong on purpose: only the interval just before is checked, so a long one further back is forgotten.
    order = sorted(intervals, key=lambda x: (x[0], -x[1]))
    kept = 0
    prev = None
    for cur in order:
        if prev is None or not (prev[0] <= cur[0] and cur[1] <= prev[1]):
            kept += 1
        prev = cur
    return kept
