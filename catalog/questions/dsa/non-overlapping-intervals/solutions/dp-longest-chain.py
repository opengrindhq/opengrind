def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    ordered = sorted(intervals, key=lambda iv: iv[1])
    # best[i]: the most intervals that can stay when ordered[i] is the last of them.
    best = [0] * len(ordered)
    for i, (start, end) in enumerate(ordered):
        before = 0  # the longest chain that finishes by this start
        for j in range(i):
            if ordered[j][1] <= start:
                before = max(before, best[j])
        best[i] = before + 1
    longest = max(best)
    removed = len(ordered) - longest
    return removed
