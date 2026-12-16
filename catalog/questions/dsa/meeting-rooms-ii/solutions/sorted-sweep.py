def min_rooms(intervals: list[list[int]]) -> int:
    n = len(intervals)
    starts = sorted(s for s, _ in intervals)
    ends = sorted(e for _, e in intervals)
    busy = best = 0
    i = j = 0
    while i < n:
        start, end = starts[i], ends[j]
        if start < end:  # at a tie the end goes first
            busy += 1
            best = max(best, busy)
            i += 1
        else:
            busy -= 1
            j += 1
    return best
