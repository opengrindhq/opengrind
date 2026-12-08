def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    # Wrong on purpose: an interval that only touches the last kept one at a point counts as overlapping.
    kept = 0
    last_end = -(10 ** 9)
    for start, end in sorted(intervals, key=lambda iv: iv[1]):
        if start > last_end:
            kept += 1
            last_end = end
    return len(intervals) - kept
