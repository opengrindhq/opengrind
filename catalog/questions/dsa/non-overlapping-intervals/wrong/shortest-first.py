def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    # Wrong on purpose: keeps the shortest intervals first rather than the ones that finish soonest.
    kept = []
    for start, end in sorted(intervals, key=lambda iv: iv[1] - iv[0]):
        if all(end <= s or start >= e for s, e in kept):
            kept.append((start, end))
    return len(intervals) - len(kept)
