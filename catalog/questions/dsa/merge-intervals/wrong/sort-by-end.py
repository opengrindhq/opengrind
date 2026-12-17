def merge(intervals: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the intervals are sorted by where they end, not where they start.
    ordered = sorted(intervals, key=lambda p: p[1])
    merged = []
    for start, end in ordered:
        if merged and start <= merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], end)
        else:
            merged.append([start, end])
    return merged
