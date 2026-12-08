def merge(intervals: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the intervals are sorted by where they end, not where they start.
    out = []
    for start, end in sorted(intervals, key=lambda p: p[1]):
        if out and start <= out[-1][1]:
            out[-1][1] = max(out[-1][1], end)
        else:
            out.append([start, end])
    return out
