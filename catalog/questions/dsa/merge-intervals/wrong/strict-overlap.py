def merge(intervals: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: an interval that only touches the one before it is kept apart.
    out = []
    for start, end in sorted(intervals):
        if out and start < out[-1][1]:
            out[-1][1] = max(out[-1][1], end)
        else:
            out.append([start, end])
    return out
