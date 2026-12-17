def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    ordered = sorted(intervals, key=lambda iv: iv[1])
    kept = 0
    last_end = -(10 ** 9)  # nothing is kept yet, so nothing is in the way
    for start, end in ordered:
        # Everything kept so far finishes by last_end, so one comparison is enough.
        if start >= last_end:
            kept += 1
            last_end = end
    removed = len(ordered) - kept
    return removed
