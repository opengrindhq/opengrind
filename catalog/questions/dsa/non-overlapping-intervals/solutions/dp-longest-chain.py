def erase_overlap_intervals(intervals: list[list[int]]) -> int:
    ordered = sorted(intervals, key=lambda iv: iv[1])
    # best[i]: the most intervals that can stay, ending with ordered[i].
    best = [1] * len(ordered)
    for i, (start, _) in enumerate(ordered):
        for j in range(i):
            if ordered[j][1] <= start:
                best[i] = max(best[i], best[j] + 1)
    return len(ordered) - max(best)
