def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    # Wrong on purpose: walks the intervals by start and always drops the later one when two overlap.
    removed = 0
    last_end = None
    for start, end in sorted(intervals):
        if last_end is not None and start < last_end:
            removed += 1
        else:
            last_end = end
    return removed
