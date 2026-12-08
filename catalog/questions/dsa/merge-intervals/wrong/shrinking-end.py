def merge(intervals: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: when an interval overlaps the one before it, the end is taken from the new one,
    # even when that one ends earlier.
    out = []
    for start, end in sorted(intervals):
        if out and start <= out[-1][1]:
            out[-1][1] = end
        else:
            out.append([start, end])
    return out
