def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    kept = 0
    last_end = -(10 ** 9)
    for start, end in sorted(intervals, key=lambda iv: iv[1]):
        if start >= last_end:
            kept += 1
            last_end = end
    return len(intervals) - kept
